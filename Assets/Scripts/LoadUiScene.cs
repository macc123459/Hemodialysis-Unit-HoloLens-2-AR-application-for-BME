using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadUiScene : MonoBehaviour
{
    public string targetSceneName;
    public Transform uiReferenceToSave;

    public void LoadScene()
    {
        if (uiReferenceToSave != null)
        {
            ScenePlacementData.SaveUiPose(uiReferenceToSave.position, uiReferenceToSave.rotation);
        }
        else
        {
            Debug.LogWarning("LoadUiScene: uiReferenceToSave is null.");
        }

        SceneManager.LoadScene(targetSceneName);
    }
}