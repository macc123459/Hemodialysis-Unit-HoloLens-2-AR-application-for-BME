using UnityEngine;

public class ArterialDomeClamp : MonoBehaviour
{
    [Header("Visual States")]
    [SerializeField] private GameObject openStateObject;   // Object 2 = open
    [SerializeField] private GameObject closedStateObject; // Object 1 = closed

    [Header("Snap Settings")]
    [SerializeField] private Transform snapPoint;          // where tube should snap to
    [SerializeField] private string tubeTag = "Tube";
    [SerializeField] private bool disablePhysicsWhenSnapped = true;

    private TubeHoldState currentTube;
    private Rigidbody currentTubeRb;
    private bool tubeInside;

    private void Start()
    {
        ShowClosed(); // default state
    }

    private void Update()
    {
        // If tube is inside trigger and user released it, snap + close clamp
        if (tubeInside && currentTube != null && !currentTube.IsHeld)
        {
            SnapTube(currentTube.transform);
            ShowClosed();

            // prevent repeated snap every frame
            tubeInside = false;
            currentTube = null;
            currentTubeRb = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(tubeTag)) return;

        TubeHoldState holdState = other.GetComponentInParent<TubeHoldState>();
        if (holdState == null) return;

        currentTube = holdState;
        currentTubeRb = other.GetComponentInParent<Rigidbody>();
        tubeInside = true;

        // If user is holding the tube while touching dome, show open clamp
        if (currentTube.IsHeld)
        {
            ShowOpen();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(tubeTag)) return;

        TubeHoldState holdState = other.GetComponentInParent<TubeHoldState>();
        if (holdState == null) return;

        currentTube = holdState;
        currentTubeRb = other.GetComponentInParent<Rigidbody>();
        tubeInside = true;

        if (currentTube.IsHeld)
        {
            ShowOpen();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(tubeTag)) return;

        TubeHoldState holdState = other.GetComponentInParent<TubeHoldState>();
        if (holdState == currentTube)
        {
            tubeInside = false;
            currentTube = null;
            currentTubeRb = null;

            // if tube leaves area, return to closed state
            ShowClosed();
        }
    }

    private void SnapTube(Transform tubeTransform)
    {
        if (snapPoint == null) return;

        if (currentTubeRb != null && disablePhysicsWhenSnapped)
        {
            currentTubeRb.velocity = Vector3.zero;
            currentTubeRb.angularVelocity = Vector3.zero;
            currentTubeRb.isKinematic = true;
        }

        tubeTransform.position = snapPoint.position;
        tubeTransform.rotation = snapPoint.rotation;
    }

    private void ShowOpen()
    {
        if (openStateObject != null) openStateObject.SetActive(true);
        if (closedStateObject != null) closedStateObject.SetActive(false);
    }

    private void ShowClosed()
    {
        if (openStateObject != null) openStateObject.SetActive(false);
        if (closedStateObject != null) closedStateObject.SetActive(true);
    }
}