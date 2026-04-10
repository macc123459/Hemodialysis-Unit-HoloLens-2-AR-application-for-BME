using TMPro;
using UnityEngine;

public class WebPopManager : MonoBehaviour
{
    [SerializeField] private GameObject popupSlate;
    [SerializeField] private TMP_Text urlText;

    private string currentUrl = "";

    private void Start()
    {
        Debug.Log("WebPopManager Start");

        if (popupSlate != null)
            popupSlate.SetActive(false);

        CheckPendingUrl();
    }

    public void CheckPendingUrl()
    {
        Debug.Log("CheckPendingUrl called");

        if (!ScanResultStore.HasPendingUrl)
        {
            Debug.Log("No pending URL found.");
            return;
        }

        currentUrl = ScanResultStore.ConsumeUrl();
        Debug.Log("Pending URL = " + currentUrl);

        if (urlText != null)
            urlText.text = "Open this webpage?\n\n" + currentUrl;

        if (popupSlate != null)
            popupSlate.SetActive(true);
    }

    public void OpenURL()
    {
        if (string.IsNullOrEmpty(currentUrl))
            return;

        Application.OpenURL(currentUrl);
    }

    public void ClosePopup()
    {
        if (popupSlate != null)
            popupSlate.SetActive(false);
    }
}