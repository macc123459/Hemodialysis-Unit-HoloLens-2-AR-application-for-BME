using UnityEngine;

public class AppManager : MonoBehaviour
{
    public static AppManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private WindowToggle windowToggle;
    [SerializeField] private SlateSceneSwitcher slateSwitcher;

    [Header("Menu page (Scene0)")]
    [SerializeField] private string menuSceneInSlate = "Scene0";

    private string lastSceneInSlate;
    private bool resumeNextOpen = false;   // set TRUE by Hide button
    private bool hasEverLoaded = false;

    private void Awake()
    {
        // Singleton (so Scene0 moved into slate can still call AppManager.Instance)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Auto-wire if you put WindowToggle/SlateSceneSwitcher on same GameObject
        if (windowToggle == null) windowToggle = GetComponent<WindowToggle>();
        if (slateSwitcher == null) slateSwitcher = GetComponent<SlateSceneSwitcher>();

        if (string.IsNullOrEmpty(lastSceneInSlate))
            lastSceneInSlate = menuSceneInSlate;
    }

    /// <summary>
    /// Hand-menu "Open" button should call this.
    /// If last action was Hide -> resume last page, otherwise go to Scene0 menu.
    /// </summary>
    public void OpenPMWindow()
    {
        if (windowToggle != null) windowToggle.Show();
        if (slateSwitcher == null) return;

        if (!hasEverLoaded)
        {
            hasEverLoaded = true;
            lastSceneInSlate = menuSceneInSlate;
            resumeNextOpen = false;
            slateSwitcher.ShowSceneInSlate(lastSceneInSlate);
            return;
        }

        if (!resumeNextOpen)
            lastSceneInSlate = menuSceneInSlate;

        slateSwitcher.ShowSceneInSlate(lastSceneInSlate);

        // consume the flag
        resumeNextOpen = false;
    }

    /// <summary>
    /// Any inside-page button (Scene0/Scene1/Scene2...) should call this.
    /// </summary>
    public void ShowSceneInSlate(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName)) return;

        hasEverLoaded = true;
        lastSceneInSlate = sceneName;
        resumeNextOpen = false;

        if (windowToggle != null) windowToggle.Show();
        if (slateSwitcher != null) slateSwitcher.ShowSceneInSlate(sceneName);
    }

    /// <summary>
    /// Hide button: hide window but next OpenPMWindow() resumes lastSceneInSlate.
    /// </summary>
    public void HidePMWindow()
    {
        resumeNextOpen = true;
        if (windowToggle != null) windowToggle.Hide();
    }


    public void BackToMenu()
    {
        hasEverLoaded = true;
        resumeNextOpen = false;
        lastSceneInSlate = menuSceneInSlate;

        if (windowToggle != null) windowToggle.Show();
        if (slateSwitcher != null) slateSwitcher.ShowSceneInSlate(menuSceneInSlate);
    }
}
