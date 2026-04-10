using UnityEngine;

public class ConstrainToLineSegment : MonoBehaviour
{
    public Vector3 localAxis = Vector3.forward; // direction in parent space
    public float min = 0f;
    public float max = 0.1f;

    private Vector3 startLocalPos;
    private Transform parentTf;

    private void Start()
    {
        parentTf = transform.parent;
        startLocalPos = transform.localPosition;
        localAxis = localAxis.normalized;
    }

    private void LateUpdate()
    {
        // Project local offset onto axis and clamp it
        Vector3 offset = transform.localPosition - startLocalPos;
        float d = Vector3.Dot(offset, localAxis);
        d = Mathf.Clamp(d, min, max);

        transform.localPosition = startLocalPos + localAxis * d;
    }
}
