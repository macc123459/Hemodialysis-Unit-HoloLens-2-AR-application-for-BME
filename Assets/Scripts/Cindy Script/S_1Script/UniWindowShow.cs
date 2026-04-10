using UnityEngine;

public class UniWindowShow : MonoBehaviour
{
    [SerializeField] private GameObject window;

    public void Show()
    {
        if (window != null)
        {
            window.SetActive(true);
        }
        else
        {
            Debug.LogWarning("UniWindowShow: window is not assigned.");
        }
    }

    public void Hide()
    {
        if (window != null)
        {
            window.SetActive(false);
        }
        else
        {
            Debug.LogWarning("UniWindowShow: window is not assigned.");
        }
    }

    public void Toggle()
    {
        if (window != null)
        {
            window.SetActive(!window.activeSelf);
        }
        else
        {
            Debug.LogWarning("UniWindowShow: window is not assigned.");
        }
    }
}