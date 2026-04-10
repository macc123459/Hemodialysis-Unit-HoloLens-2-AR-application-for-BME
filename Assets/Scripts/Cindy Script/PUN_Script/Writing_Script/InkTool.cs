using Photon.Pun;
using UnityEngine;

public class InkTool : MonoBehaviour
{
    public Camera cam;
    public LayerMask drawPlaneLayers = ~0;
    public float maxDistance = 200f;

    private StrokeNetwork currentStroke;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
#if UNITY_WSA && !UNITY_EDITOR
        return;
#endif
        if (cam == null) cam = Camera.main;

        if (ModeManager.Instance == null || ModeManager.Instance.CurrentMode != InteractionMode.Write)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (!PhotonNetwork.InRoom) return;

            GameObject go = PhotonNetwork.Instantiate("PhotonPrefabs/Stroke", Vector3.zero, Quaternion.identity);
            currentStroke = go.GetComponent<StrokeNetwork>();

            Debug.Log("[InkTool] Stroke created");
        }

        if (Input.GetMouseButton(0) && currentStroke != null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, drawPlaneLayers))
            {
                currentStroke.TryAddPoint(hit.point);
            }
        }

        if (Input.GetMouseButtonUp(0) && currentStroke != null)
        {
            currentStroke.CommitStroke();

            if (NetworkSelectionManager.Instance != null)
            {
                PhotonView pv = currentStroke.GetComponent<PhotonView>();
                if (pv != null)
                    NetworkSelectionManager.Instance.RegisterStroke(pv.ViewID);
            }

            currentStroke = null;
        }
    }
}