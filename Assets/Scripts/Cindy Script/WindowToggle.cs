using UnityEngine;

public class WindowToggle : MonoBehaviour
{
    public GameObject windowRoot;            
    public SlateContentLoader contentLoader; 

    public void Toggle()
    {
        if (windowRoot == null) return;

        bool willShow = !windowRoot.activeSelf;
        windowRoot.SetActive(willShow);

        if (willShow && contentLoader != null)
            contentLoader.EnsureLoaded();
    }

    public void Show()
    {
        if (windowRoot == null) return;
        windowRoot.SetActive(true);
        if (contentLoader != null) contentLoader.EnsureLoaded();
    }

    public void Hide()
    {
        if (windowRoot == null) return;
        windowRoot.SetActive(false);
    }
}
