using UnityEngine;
using Photon.Pun;

public class MouseRayInteractor : MonoBehaviour
{
    [Header("Ray Settings")]
    public Camera cam;
    public LayerMask interactLayers = ~0;
    public float maxDistance = 100f;

    private MouseHoverHighlight currentHover;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
#if UNITY_WSA && !UNITY_EDITOR
        return;
#endif
        if (cam == null) cam = Camera.main;

        // 只在 Highlight mode 工作
        if (ModeManager.Instance != null && ModeManager.Instance.CurrentMode != InteractionMode.Highlight)
        {
            if (currentHover != null)
            {
                currentHover.SetHover(false);
                currentHover = null;
            }
            return;
        }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        bool hitSomething = Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactLayers);

        // Hover
        MouseHoverHighlight nextHover = null;
        if (hitSomething)
            nextHover = hit.collider.GetComponentInParent<MouseHoverHighlight>();

        if (currentHover != nextHover)
        {
            if (currentHover != null) currentHover.SetHover(false);
            currentHover = nextHover;
            if (currentHover != null) currentHover.SetHover(true);
        }

        // Click select
        if (Input.GetMouseButtonDown(0) && hitSomething)
        {
            PhotonView pv = hit.collider.GetComponentInParent<PhotonView>();
            if (pv != null && NetworkSelectionManager.Instance != null)
            {
                Debug.Log("[MouseRayInteractor] Click select: " + pv.name + " ViewID=" + pv.ViewID);
                NetworkSelectionManager.Instance.TrySelect(pv);
            }
        }
    }
}