using System.Collections;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;

public class TwoStageORingSnap : MonoBehaviour
{
    [Header("Stage Targets")]
    public Transform wrongSlot;   // Drag GhostTilled_oRing here
    public Transform finalSlot;   // Drag Ghost_oRing here

    [Header("Ghost Objects")]
    public GameObject wrongGhostObject;    // wrong / red ghost
    public GameObject finalGhostObject;    // final / green ghost

    [Header("Snap Ranges")]
    public float snapRangeWrong = 0.06f;
    public float snapRangeFinal = 0.06f;

    [Header("Snap Animation")]
    public float snapDuration = 0.12f;

    [Header("UI")]
    public GameObject instructionPanel;

    [Header("Optional Highlight (final ghost)")]
    public GameObject finalGhostHighlight;

    [Header("MRTK")]
    public ObjectManipulator manipulator;

    [Header("Grease Step")]
    public bool requireGreaseBeforeSnap = true;
    public string greaseTag = "Grease";
    public Renderer ringRenderer;              // assign New_oRing mesh renderer
    public Color greasedColor = Color.yellow;  // choose your grease color
    public bool useEmissionForGrease = false;
    public Color emissionColor = Color.yellow;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip greaseSound;
    public AudioClip snapWrongSound;
    public AudioClip snapFinalSound;

    private Rigidbody rb;
    private bool isSnapping;
    private bool instructionAcknowledged = false;
    private bool isGreased = false;

    private Material runtimeMat;
    private Color originalColor;
    private bool hasStoredOriginalColor = false;

    private enum Stage { Free, WaitingForPush, Completed }
    private Stage stage = Stage.Free;

    private Coroutine snapRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (manipulator == null) manipulator = GetComponent<ObjectManipulator>();

        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (finalGhostHighlight != null) finalGhostHighlight.SetActive(false);

        if (wrongGhostObject != null) wrongGhostObject.SetActive(false);
        if (finalGhostObject != null) finalGhostObject.SetActive(false);

        if (ringRenderer == null)
            ringRenderer = GetComponentInChildren<Renderer>();

        if (ringRenderer != null)
        {
            runtimeMat = ringRenderer.material; // creates instance for this object only

            if (runtimeMat.HasProperty("_Color"))
            {
                originalColor = runtimeMat.color;
                hasStoredOriginalColor = true;
            }
        }
    }

    public void OnGrab()
    {
        if (stage == Stage.Completed) return;

        if (snapRoutine != null)
        {
            StopCoroutine(snapRoutine);
            snapRoutine = null;
            isSnapping = false;
        }

        if (rb != null) rb.isKinematic = false;
        if (manipulator != null) manipulator.enabled = true;
    }

    public void OnRelease()
    {
        if (stage != Stage.Free || wrongSlot == null || isSnapping) return;

        // Must grease first
        if (requireGreaseBeforeSnap && !isGreased)
        {
            Debug.Log("New_oRing must be greased before placement.");
            return;
        }

        float dWrong = Vector3.Distance(transform.position, wrongSlot.position);
        if (dWrong <= snapRangeWrong)
        {
            SnapTo(wrongSlot, () =>
            {
                PlaySound(snapWrongSound);

                stage = Stage.WaitingForPush;
                ShowInstructionAndLock();

                if (wrongGhostObject != null) wrongGhostObject.SetActive(true);
                if (finalGhostObject != null) finalGhostObject.SetActive(false);
            });
        }
    }

    private void ShowInstructionAndLock()
    {
        instructionAcknowledged = false;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (manipulator != null) manipulator.enabled = false;

        if (instructionPanel != null) instructionPanel.SetActive(true);
        if (finalGhostHighlight != null) finalGhostHighlight.SetActive(true);
    }

    public void CloseInstruction()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
        instructionAcknowledged = true;
    }

    public void PushToFinal()
    {
        if (stage != Stage.WaitingForPush || !instructionAcknowledged || finalSlot == null || isSnapping)
            return;

        SnapTo(finalSlot, () =>
        {
            stage = Stage.Completed;

            PlaySound(snapFinalSound);

            if (rb != null) rb.isKinematic = true;
            if (manipulator != null) manipulator.enabled = false;

            if (finalGhostHighlight != null) finalGhostHighlight.SetActive(false);

            if (wrongGhostObject != null) wrongGhostObject.SetActive(false);
            if (finalGhostObject != null) finalGhostObject.SetActive(true);

            Debug.Log("Training complete: O-ring seated correctly.");
        });
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!requireGreaseBeforeSnap) return;
        if (isGreased) return;
        if (!other.CompareTag(greaseTag)) return;

        ApplyGrease();
    }

    private void ApplyGrease()
    {
        isGreased = true;

        if (runtimeMat != null)
        {
            if (runtimeMat.HasProperty("_Color"))
            {
                runtimeMat.color = greasedColor;
            }

            if (useEmissionForGrease && runtimeMat.HasProperty("_EmissionColor"))
            {
                runtimeMat.EnableKeyword("_EMISSION");
                runtimeMat.SetColor("_EmissionColor", emissionColor);
            }
        }

        PlaySound(greaseSound);
        Debug.Log("New_oRing greased successfully.");
    }

    public void ResetGreaseVisual()
    {
        isGreased = false;

        if (runtimeMat != null && hasStoredOriginalColor && runtimeMat.HasProperty("_Color"))
        {
            runtimeMat.color = originalColor;
        }

        if (runtimeMat != null && runtimeMat.HasProperty("_EmissionColor"))
        {
            runtimeMat.SetColor("_EmissionColor", Color.black);
        }
    }

    private void SnapTo(Transform target, System.Action onDone)
    {
        if (snapRoutine != null) StopCoroutine(snapRoutine);
        snapRoutine = StartCoroutine(SnapRoutine(target, onDone));
    }

    private IEnumerator SnapRoutine(Transform target, System.Action onDone)
    {
        isSnapping = true;

        Vector3 p0 = transform.position;
        Quaternion r0 = transform.rotation;

        Vector3 p1 = target.position;
        Quaternion r1 = target.rotation;

        if (snapDuration <= 0f)
        {
            transform.SetPositionAndRotation(p1, r1);
        }
        else
        {
            float t = 0f;
            float dur = Mathf.Max(0.0001f, snapDuration);

            while (t < dur)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / dur);
                transform.position = Vector3.Lerp(p0, p1, u);
                transform.rotation = Quaternion.Slerp(r0, r1, u);
                t += Time.deltaTime;
                yield return null;
            }

            transform.SetPositionAndRotation(p1, r1);
        }

        snapRoutine = null;
        isSnapping = false;

        onDone?.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (wrongSlot != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(wrongSlot.position, snapRangeWrong);
        }

        if (finalSlot != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(finalSlot.position, snapRangeFinal);
        }
    }
#endif
}