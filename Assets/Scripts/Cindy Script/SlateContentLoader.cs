using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlateContentLoader : MonoBehaviour
{
    [Header("Scene Content")]
    public string sceneName = "Scene0";
    public string rootObjectName = "Scene0_Root";
    public Transform contentAnchor;

    [Header("Options")]
    public bool unloadAdditiveSceneAfterMove = true;

    [Header("Placement in slate (local to ContentAnchor)")]
    public Vector3 localPositionInSlate = new Vector3(0f, 0f, -0.002f); 
    public Vector3 localEulerInSlate = Vector3.zero;
    public Vector3 localScaleInSlate = Vector3.one;

    private bool isLoaded = false;
    private bool isLoading = false;
    private GameObject loadedRoot;

    public void EnsureLoaded()
    {
        if (isLoaded || isLoading) return;
        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        isLoading = true;

        if (contentAnchor == null)
        {
            Debug.LogError("[SlateContentLoader] contentAnchor not assigned.");
            isLoading = false;
            yield break;
        }

        // 1) Load additive scene if needed
        Scene loadedScene = SceneManager.GetSceneByName(sceneName);
        if (!loadedScene.IsValid() || !loadedScene.isLoaded)
        {
            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (op == null)
            {
                Debug.LogError("[SlateContentLoader] LoadSceneAsync returned null. Is Scene0 in Build Settings?");
                isLoading = false;
                yield break;
            }
            while (!op.isDone) yield return null;

            loadedScene = SceneManager.GetSceneByName(sceneName);
        }

        if (!loadedScene.IsValid() || !loadedScene.isLoaded)
        {
            Debug.LogError("[SlateContentLoader] Scene is not loaded: " + sceneName);
            isLoading = false;
            yield break;
        }

        // 2) Find Scene0_Root in that scene (more reliable than GameObject.Find)
        loadedRoot = null;
        foreach (var go in loadedScene.GetRootGameObjects())
        {
            if (go.name == rootObjectName)
            {
                loadedRoot = go;
                break;
            }
        }

        if (loadedRoot == null)
        {
            Debug.LogError($"[SlateContentLoader] Cannot find '{rootObjectName}' in scene '{sceneName}'. " +
                           $"Make sure Scene0 has a root GameObject named '{rootObjectName}'.");
            isLoading = false;
            yield break;
        }

        // 3) Move root out to active scene so it survives unloading the additive scene
        SceneManager.MoveGameObjectToScene(loadedRoot, SceneManager.GetActiveScene());

        // 4) Parent into ContentAnchor and reset transform
        loadedRoot.transform.SetParent(contentAnchor, worldPositionStays: false);
        loadedRoot.transform.localPosition = localPositionInSlate;
        loadedRoot.transform.localRotation = Quaternion.Euler(localEulerInSlate);
        loadedRoot.transform.localScale = localScaleInSlate;

        isLoaded = true;
        isLoading = false;

        // 5) Optionally unload the additive scene shell (root already moved out)
        if (unloadAdditiveSceneAfterMove)
        {
            var unload = SceneManager.UnloadSceneAsync(sceneName);
            while (unload != null && !unload.isDone) yield return null;
        }

        Debug.Log("[SlateContentLoader] Loaded and attached content successfully.");
    }
}
