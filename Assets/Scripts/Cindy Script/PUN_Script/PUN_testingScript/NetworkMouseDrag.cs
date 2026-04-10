using UnityEngine;
using Photon.Pun;

[RequireComponent(typeof(Collider))]
public class NetworkMouseDrag : MonoBehaviourPun
{
    public Camera cam;
    public LayerMask dragLayers = ~0;
    public float maxRayDistance = 200f;

    private bool dragging;
    private Plane dragPlane;
    private Vector3 offset;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (ModeManager.Instance != null && ModeManager.Instance.CurrentMode != InteractionMode.Move)
        {
            return;
        }
#if UNITY_WSA && !UNITY_EDITOR
        return;
#endif
        if (cam == null) cam = Camera.main;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, dragLayers))
                return;

            if (hit.collider.GetComponentInParent<NetworkMouseDrag>() != this)
                return;

           
            if (!photonView.IsMine)
                photonView.TransferOwnership(PhotonNetwork.LocalPlayer);

            if (!photonView.IsMine) return;

            dragging = true;

            
            dragPlane = new Plane(-cam.transform.forward, transform.position);

            // ­p offset
            if (dragPlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                offset = transform.position - hitPoint;
            }
        }

        if (Input.GetMouseButton(0) && dragging)
        {
            if (!photonView.IsMine) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (dragPlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                transform.position = hitPoint + offset;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }
    }
}
