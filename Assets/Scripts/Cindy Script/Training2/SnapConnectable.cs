using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;

public class SnapConnectable : MonoBehaviour
{
    public bool IsHeld { get; private set; }
    public bool IsSnapped { get; private set; }

    private ObjectManipulator manipulator;
    private Rigidbody rb;

    private void Awake()
    {
        manipulator = GetComponent<ObjectManipulator>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (manipulator != null)
        {
            manipulator.OnManipulationStarted.AddListener(OnGrab);
            manipulator.OnManipulationEnded.AddListener(OnRelease);
        }
    }

    private void OnDisable()
    {
        if (manipulator != null)
        {
            manipulator.OnManipulationStarted.RemoveListener(OnGrab);
            manipulator.OnManipulationEnded.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(ManipulationEventData data)
    {
        IsHeld = true;

        if (IsSnapped)
        {
            transform.SetParent(null);
            IsSnapped = false;

            if (rb != null)
            {
                rb.isKinematic = false;
            }
        }
    }

    private void OnRelease(ManipulationEventData data)
    {
        IsHeld = false;
    }

    public void SnapTo(Transform snapPoint)
    {
        if (snapPoint == null) return;

        transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);
        transform.SetParent(snapPoint);
        IsSnapped = true;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }
}