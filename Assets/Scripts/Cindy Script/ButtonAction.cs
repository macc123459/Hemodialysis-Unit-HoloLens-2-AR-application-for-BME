using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonAction : MonoBehaviour
{
    public enum ActionType
    {
        LoadScene,
        LoadPreviousScene,
        ToggleObjectActive,
        SetObjectActive,
        QuitApp,
        OpenURL
    }

    [Header("Action")]
    [SerializeField] private ActionType action = ActionType.LoadScene;

    [Header("Scene (for LoadScene)")]
    [SerializeField] private string sceneName = "";

    [SerializeField] private LoadSceneMode loadMode = LoadSceneMode.Single;
    [SerializeField] private bool asyncLoad = false;

    [Header("Target Object (for Toggle/SetActive)")]
    [SerializeField] private GameObject targetObject;
    [SerializeField] private bool setActiveValue = true;

    [Header("URL (for OpenURL)")]
    [SerializeField] private string url = "";

    [Header("Optional Delay")]
    [SerializeField] private float delaySeconds = 0f;

    // Call this from MRTK Interactable -> OnClick
    public void Execute()
    {
        if (delaySeconds > 0f) StartCoroutine(ExecuteAfterDelay());
        else ExecuteNow();
    }

    IEnumerator ExecuteAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);
        ExecuteNow();
    }

    void ExecuteNow()
    {
        switch (action)
        {
            case ActionType.LoadScene:
                if (!string.IsNullOrEmpty(sceneName))
                {
                    if (asyncLoad) SceneManager.LoadSceneAsync(sceneName, loadMode);
                    else SceneManager.LoadScene(sceneName, loadMode);
                }
                break;

            case ActionType.LoadPreviousScene:
                {
                    int current = SceneManager.GetActiveScene().buildIndex;
                    int prev = current - 1;
                    if (prev >= 0) SceneManager.LoadScene(prev);
                }
                break;

            case ActionType.ToggleObjectActive:
                if (targetObject != null)
                    targetObject.SetActive(!targetObject.activeSelf);
                break;

            case ActionType.SetObjectActive:
                if (targetObject != null)
                    targetObject.SetActive(setActiveValue);
                break;

            case ActionType.QuitApp:
                Application.Quit();
#if UNITY_EDITOR
                Debug.Log("QuitApp called (won't quit in Editor).");
#endif
                break;

            case ActionType.OpenURL:
                if (!string.IsNullOrEmpty(url))
                    Application.OpenURL(url);
                break;
        }
    }

    // Optional helper methods if you prefer passing parameters in OnClick:
    public void LoadSceneByName(string name)
    {
        if (!string.IsNullOrEmpty(name))
            SceneManager.LoadScene(name);
    }

    public void SetActive(GameObject obj, bool value)
    {
        if (obj != null) obj.SetActive(value);
    }
}
