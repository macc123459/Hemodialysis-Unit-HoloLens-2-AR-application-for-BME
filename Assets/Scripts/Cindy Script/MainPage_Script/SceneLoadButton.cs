using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadButton : MonoBehaviour
{
    [Header("Target Scene")]
    [SerializeField] private string sceneName;

    [Header("Load Options")]
    [SerializeField] private LoadSceneMode loadMode = LoadSceneMode.Single; 
    [SerializeField] private bool preventDoubleClick = true;

    private static bool s_isLoading;
    public void Load()
    {
        if (preventDoubleClick && s_isLoading) return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("[SceneLoadButton] sceneName is empty. Please set it in Inspector.", this);
            return;
        }

        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        s_isLoading = true;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SceneLoadButton] Scene '{sceneName}' is not in Build Settings.", this);
            s_isLoading = false;
            yield break;
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, loadMode);
        while (op != null && !op.isDone)
            yield return null;

        s_isLoading = false;
    }
}
