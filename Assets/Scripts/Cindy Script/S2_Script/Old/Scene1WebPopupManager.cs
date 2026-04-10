using UnityEngine;

public class Scene1WebPopupManager : MonoBehaviour
{
    [Header("References")]
    public Transform mainSlate;
    public GameObject webPopupPrefab;
    public Transform fallbackCamera;

    [Header("Popup Placement")]
    public Vector3 localOffsetFromSlate = new Vector3(0.35f, 0f, 0f);

    private GameObject currentPopup;

    private void Start()
    {
        TryOpenPendingUrl();
    }

    public void TryOpenPendingUrl()
    {
        if (!ScanResultStore.HasPendingUrl)
            return;

        string url = ScanResultStore.ConsumeUrl();
        OpenPopup(url);
    }

    public void OpenPopup(string url)
    {
        if (string.IsNullOrEmpty(url) || webPopupPrefab == null)
            return;

        if (currentPopup != null)
            Destroy(currentPopup);

        if (mainSlate != null)
        {
            currentPopup = Instantiate(webPopupPrefab, mainSlate.parent);
            currentPopup.transform.position = mainSlate.position + mainSlate.right * localOffsetFromSlate.x
                                                           + mainSlate.up * localOffsetFromSlate.y
                                                           + mainSlate.forward * localOffsetFromSlate.z;
            currentPopup.transform.rotation = mainSlate.rotation;
        }
        else
        {
            Transform cam = fallbackCamera != null ? fallbackCamera : Camera.main.transform;

            currentPopup = Instantiate(webPopupPrefab);
            currentPopup.transform.position = cam.position + cam.forward * 1.2f + cam.right * 0.35f;
            currentPopup.transform.rotation = Quaternion.LookRotation(currentPopup.transform.position - cam.position);
            currentPopup.transform.Rotate(0f, 180f, 0f);
        }

        WebPopupPanel panel = currentPopup.GetComponent<WebPopupPanel>();
        if (panel != null)
        {
            panel.LoadUrl(url);
        }
        else
        {
            Debug.LogWarning("WebPopupPrefab has no WebPopupPanel script.");
        }
    }

    public void ClosePopup()
    {
        if (currentPopup != null)
            Destroy(currentPopup);
    }
}