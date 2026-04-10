using TMPro;
using UnityEngine;

public class WebPopupPanel : MonoBehaviour
{
    public TMP_Text urlText;

    public void LoadUrl(string url)
    {
        Debug.Log("Load popup URL: " + url);

        if (urlText != null)
            urlText.text = url;
    }

    public void CloseSelf()
    {
        Destroy(gameObject);
    }
}