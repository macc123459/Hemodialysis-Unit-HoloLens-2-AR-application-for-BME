using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadModelScene : MonoBehaviour
{
    public string targetSceneName;
    public Transform entryReference;

    public void LoadScene()
    {
        if (entryReference != null)
        {
            ScenePlacementData.SaveModelEntryPose(entryReference.position, entryReference.rotation);
        }
        else
        {
            Debug.LogWarning("LoadModelScene: entryReference is null.");
        }

        SceneManager.LoadScene(targetSceneName);
    }
}