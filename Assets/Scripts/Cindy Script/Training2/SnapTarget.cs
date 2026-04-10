using UnityEngine;

public class SnapTarget : MonoBehaviour
{
    [Header("What can snap here")]
    [SerializeField] private string acceptedTag = "Connector";

    [Header("Where it should stick")]
    [SerializeField] private Transform snapPoint;

    private SnapConnectable candidate;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(acceptedTag)) return;

        candidate = other.GetComponentInParent<SnapConnectable>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(acceptedTag)) return;

        var connectable = other.GetComponentInParent<SnapConnectable>();
        if (connectable == null) return;

        candidate = connectable;

        // snap when released inside trigger
        if (!connectable.IsHeld && !connectable.IsSnapped)
        {
            connectable.SnapTo(snapPoint != null ? snapPoint : transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(acceptedTag)) return;

        var connectable = other.GetComponentInParent<SnapConnectable>();
        if (candidate == connectable)
        {
            candidate = null;
        }
    }
}