using UnityEngine;

public class SimpleScannerOverlayLauncher : MonoBehaviour
{
    [SerializeField] private GameObject scannerOverlayRoot;

    public void OpenScannerOverlay()
    {
        Debug.Log("OpenScannerOverlay button clicked");

        if (scannerOverlayRoot == null)
        {
            Debug.LogWarning("scannerOverlayRoot is not assigned");
            return;
        }

        scannerOverlayRoot.SetActive(true);
        Debug.Log("scannerOverlayRoot SetActive(true)");
    }
}