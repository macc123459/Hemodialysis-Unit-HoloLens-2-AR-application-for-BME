using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ORingExtractionConstraint : MonoBehaviour
{
    [Header("Coupling reference (required)")]
    public Transform axisOrigin;       // groove center / seated reference
    public Transform axisDirection;    // outward direction (use its forward)

    [Header("Optional mouth gate (recommended)")]
    public Collider mouthTrigger;      // collider placed at the mouth region (can be trigger or normal)

    [Header("Limits (meters)")]
    public float minDistance = 0.0f;   // fully seated at origin
    public float maxDistance = 0.025f; // max constrained slide
    public float freeDistance = 0.020f; // if no mouthTrigger, this distance will switch to free

    [Header("Follow")]
    public bool matchRotationToTool = true;

    [Header("Debug")]
    public bool debugLogs = false;

    private Rigidbody rb;
    private Collider ringCol;
    private Transform toolTip;
    private bool hooked;
    private bool free;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ringCol = GetComponent<Collider>();

        // Stability: we manually drive transform, so keep kinematic
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    // Called by ToolTipHookSimple when tip touches O-ring
    public void HookToTool(Transform toolTipTransform)
    {
        toolTip = toolTipTransform;
        hooked = true;
        free = false;

        if (debugLogs) Debug.Log($"[ORingConstraint] Hooked to {toolTip.name}", this);
    }

    public void Unhook()
    {
        hooked = false;
        toolTip = null;
        if (debugLogs) Debug.Log("[ORingConstraint] Unhook", this);
    }

    void LateUpdate()
    {
        if (!hooked || toolTip == null) return;
        if (axisOrigin == null || axisDirection == null) return;

        Vector3 origin = axisOrigin.position;
        Vector3 axis = axisDirection.forward.normalized;

        if (!free)
        {
            // Project tool tip onto axis, clamp within [min, max]
            Vector3 v = toolTip.position - origin;
            float t = Vector3.Dot(v, axis);
            float clampedT = Mathf.Clamp(t, minDistance, maxDistance);

            transform.position = origin + axis * clampedT;

            if (matchRotationToTool)
                transform.rotation = toolTip.rotation;

            // Gate to free:
            // 1) mouthTrigger overlap (if provided)
            if (mouthTrigger != null && IsOverlappingMouth())
            {
                SetFree("mouth overlap");
            }
            // 2) distance threshold (fallback)
            else if (mouthTrigger == null && clampedT >= freeDistance)
            {
                SetFree("distance threshold");
            }
        }
        else
        {
            // Free mode: fully follow tip
            transform.position = toolTip.position;
            if (matchRotationToTool) transform.rotation = toolTip.rotation;
        }
    }

    private bool IsOverlappingMouth()
    {
        if (ringCol == null || mouthTrigger == null) return false;

        // Physics.ComputePenetration works even if mouthTrigger is trigger collider
        bool overlapped = Physics.ComputePenetration(
            ringCol, transform.position, transform.rotation,
            mouthTrigger, mouthTrigger.transform.position, mouthTrigger.transform.rotation,
            out _, out _
        );

        return overlapped;
    }

    private void SetFree(string reason)
    {
        free = true;
        if (debugLogs) Debug.Log($"[ORingConstraint] SetFree because: {reason}", this);
    }
}
