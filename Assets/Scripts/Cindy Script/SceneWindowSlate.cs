using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlateSceneWindow : MonoBehaviour
{
    [Header("Scene to show in this window")]
    public string sceneName = "Scene0";
    public string rootObjectName = "Scene0_Root";
    public Transform contentAnchor;

    public System.Action onClosed;

    private bool opened = false;
    private bool closing = false;
    private GameObject loadedRoot; 

    public void Open()
    {
        if (opened) return;
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        opened = true;

        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        while (!op.isDone) yield return null;

        Scene loaded = SceneManager.GetSceneByName(sceneName);
        if (!loaded.IsValid())
        {
            Debug.LogError($"Scene not found: {sceneName}");
            yield break;
        }

        if (contentAnchor == null)
        {
            Debug.LogError("contentAnchor is not assigned.");
            yield break;
        }

        // §ä Scene0_Root
        loadedRoot = GameObject.Find(rootObjectName);

        if (loadedRoot != null)
        {
            SceneManager.MoveGameObjectToScene(loadedRoot, SceneManager.GetActiveScene());

            loadedRoot.transform.SetParent(contentAnchor, worldPositionStays: false);
            loadedRoot.transform.localPosition = Vector3.zero;
            loadedRoot.transform.localRotation = Quaternion.identity;
            loadedRoot.transform.localScale = Vector3.one;
        }
        else
        {
            Debug.LogWarning($"Cannot find '{rootObjectName}'. Will parent all root objects instead.");
            foreach (var go in loaded.GetRootGameObjects())
            {
                SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
                go.transform.SetParent(contentAnchor, worldPositionStays: false);
            }
        }
    }

    public void Close()
    {
        if (closing) return;
        StartCoroutine(CloseRoutine());
    }

    IEnumerator CloseRoutine()
    {
        closing = true;

        if (SceneManager.GetSceneByName(sceneName).IsValid())
        {
            var op = SceneManager.UnloadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;
        }

        if (loadedRoot != null) Destroy(loadedRoot);

        onClosed?.Invoke();
        Destroy(gameObject);
    }
}
