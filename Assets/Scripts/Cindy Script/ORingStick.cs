using UnityEngine;

public class ORingStick : MonoBehaviour
{
    [Header("Follow settings")]
    public bool followPosition = true;
    public bool followRotation = true;
    public bool keepLocalOffset = true;
    public bool useParenting = true;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip attachSound;

    private Transform followTarget;
    private Vector3 localPosOffset;
    private Quaternion localRotOffset;

    public bool IsAttached => followTarget != null;

    public void AttachTo(Transform tip)
    {
        if (tip == null || IsAttached) return; // ✅ prevent repeat ding

        followTarget = tip;

        if (keepLocalOffset)
        {
            localPosOffset = tip.InverseTransformPoint(transform.position);
            localRotOffset = Quaternion.Inverse(tip.rotation) * transform.rotation;
        }
        else
        {
            localPosOffset = Vector3.zero;
            localRotOffset = Quaternion.identity;
        }

        if (useParenting)
        {
            transform.SetParent(tip, true);
        }

        PlayAttachSound(); 
    }

    public void Detach()
    {
        followTarget = null;
        transform.SetParent(null, true);
    }

    private void LateUpdate()
    {
        if (followTarget == null) return;

        if (!useParenting)
        {
            if (followPosition)
                transform.position = followTarget.TransformPoint(localPosOffset);

            if (followRotation)
                transform.rotation = followTarget.rotation * localRotOffset;
        }
    }

    private void PlayAttachSound()
    {
        if (audioSource != null && attachSound != null)
        {
            audioSource.PlayOneShot(attachSound);
        }
    }
}