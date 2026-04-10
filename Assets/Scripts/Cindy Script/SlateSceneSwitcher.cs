using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlateSceneSwitcher : MonoBehaviour
{
    [Header("Where to put the loaded content")]
    [SerializeField] private Transform contentAnchor; // POP_PMWindow/.../ContentAnchor

    [Header("Root object name (optional)")]
    [Tooltip("If empty, it will try '<SceneName>_Root'. If set, it will use this name first.")]
    [SerializeField] private string rootObjectName = ""; // leave empty recommended

    [Header("Options")]
    [SerializeField] private bool unloadAdditiveSceneAfterMove = true;

    [Header("Placement in slate (local to ContentAnchor)")]
    [SerializeField] private Vector3 localPos = new Vector3(0f, 0f, -0.002f);
    [SerializeField] private Vector3 localEuler = Vector3.zero;
    [SerializeField] private Vector3 localScale = Vector3.one;

    private bool isBusy = false;
    private GameObject currentRoot = null;
    private string currentSceneName = null;

    /// <summary>
    /// Call this from buttons (OnClick). Put the scene name in the string field.
    /// </summary>
    public void ShowSceneInSlate(string sceneName)
    {
        if (isBusy) return;
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("[SlateSceneSwitcher] sceneName is empty.");
            return;
        }
        StartCoroutine(SwitchRoutine(sceneName));
    }

    private IEnumerator SwitchRoutine(string sceneName)
    {
        isBusy = true;

        if (contentAnchor == null)
        {
            Debug.LogError("[SlateSceneSwitcher] contentAnchor not assigned.");
            isBusy = false;
            yield break;
        }

        // 0) Remove previous content to avoid duplicate roots
        if (currentRoot != null)
        {
            Destroy(currentRoot);
            currentRoot = null;
            currentSceneName = null;
        }

        // 1) Load additive scene if needed
        Scene loadedScene = SceneManager.GetSceneByName(sceneName);
        if (!loadedScene.IsValid() || !loadedScene.isLoaded)
        {
            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (op == null)
            {
                Debug.LogError($"[SlateSceneSwitcher] LoadSceneAsync returned null. Is '{sceneName}' in Build Settings?");
                isBusy = false;
                yield break;
            }
            while (!op.isDone) yield return null;

            loadedScene = SceneManager.GetSceneByName(sceneName);
        }

        if (!loadedScene.IsValid() || !loadedScene.isLoaded)
        {
            Debug.LogError($"[SlateSceneSwitcher] Scene not loaded: {sceneName}");
            isBusy = false;
            yield break;
        }

        // 2) Find root object in that scene
        string tryName1 = string.IsNullOrEmpty(rootObjectName) ? $"{sceneName}_Root" : rootObjectName;
        string tryName2 = $"{sceneName}_Root";

        GameObject foundRoot = null;

        foreach (var go in loadedScene.GetRootGameObjects())
        {
            if (go.name == tryName1 || go.name == tryName2)
            {
                foundRoot = go;
                break;
            }
        }

        if (foundRoot == null)
        {
            // fallback: try any root that ends with "_Root"
            foreach (var go in loadedScene.GetRootGameObjects())
            {
                if (go.name.EndsWith("_Root"))
                {
                    foundRoot = go;
                    break;
                }
            }
        }

        if (foundRoot == null)
        {
            Debug.LogError($"[SlateSceneSwitcher] Cannot find root in '{sceneName}'. " +
                           $"Expected '{tryName1}' (or '{tryName2}').");
            isBusy = false;
            yield break;
        }

        // 3) Move root to active scene so it survives unloading additive scene
        SceneManager.MoveGameObjectToScene(foundRoot, SceneManager.GetActiveScene());

        // 4) Parent into ContentAnchor and apply local transform
        foundRoot.transform.SetParent(contentAnchor, worldPositionStays: false);
        foundRoot.transform.localPosition = localPos;
        foundRoot.transform.localRotation = Quaternion.Euler(localEuler);
        foundRoot.transform.localScale = localScale;

        currentRoot = foundRoot;
        currentSceneName = sceneName;

        // 5) Optionally unload additive scene shell
        if (unloadAdditiveSceneAfterMove)
        {
            var unload = SceneManager.UnloadSceneAsync(sceneName);
            while (unload != null && !unload.isDone) yield return null;
        }

        isBusy = false;
    }
}
