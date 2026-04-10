using UnityEngine;

public class ToolTipHookSimple : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public Transform toolTip;       
    public bool debugLogs = true;
    public bool detachOnExit = false;  

    private void Reset() => toolTip = transform;
    private void Awake() { if (toolTip == null) toolTip = transform; }

    private void OnTriggerEnter(Collider other)
    {
        if (debugLogs)
            Debug.Log($"[Tip] ENTER hit: {other.name} (tag={other.tag})", this);

        if (!other.CompareTag("ORing")) return;

        var stick = other.GetComponentInParent<ORingStick>();
        if (stick == null)
        {
            if (debugLogs) Debug.LogWarning($"[Tip] Hit ORing but no ORingStick found on {other.name} or parent.", this);
            return;
        }

        stick.AttachTo(toolTip);

        if (debugLogs) Debug.Log($"[Tip] Attached ORingStick to: {toolTip.name}", this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!detachOnExit) return;
        if (!other.CompareTag("ORing")) return;

        var stick = other.GetComponentInParent<ORingStick>();
        if (stick != null) stick.Detach();

        if (debugLogs) Debug.Log($"[Tip] EXIT -> Detach {other.name}", this);
    }

    private void OnTriggerStay(Collider other)
    {
        
    }
}
