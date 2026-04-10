using UnityEngine;

public class ScannerOverlayLauncher : MonoBehaviour
{
    [SerializeField] private GameObject scannerOverlayPrefab;
    [SerializeField] private Transform cameraAnchor;

    [Header("Overlay Placement")]
    [SerializeField] private Vector3 localPosition = new Vector3(0.22f, 0.08f, 0.55f);
    [SerializeField] private Vector3 localEulerAngles = Vector3.zero;

    private GameObject scannerInstance;

    public void OpenScannerOverlay()
    {
        if (scannerOverlayPrefab == null)
        {
            Debug.LogWarning("Scanner overlay prefab is not assigned.");
            return;
        }

        Transform parent = cameraAnchor != null ? cameraAnchor : Camera.main.transform;

        if (scannerInstance == null)
        {
            scannerInstance = Instantiate(scannerOverlayPrefab, parent);
        }
        else
        {
            scannerInstance.SetActive(true);
            scannerInstance.transform.SetParent(parent, false);
        }

        scannerInstance.transform.localPosition = localPosition;
        scannerInstance.transform.localEulerAngles = localEulerAngles;
        scannerInstance.transform.localScale = Vector3.one;
    }
}