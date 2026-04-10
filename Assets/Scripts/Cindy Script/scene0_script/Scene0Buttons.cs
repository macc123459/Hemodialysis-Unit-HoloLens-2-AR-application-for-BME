using UnityEngine;

public class Scene0Buttons : MonoBehaviour
{
    // One function for all button 1,2,3
    public void OpenSceneInSlate(string sceneName)
    {
        if (AppManager.Instance == null)
        {
            Debug.LogError("[Scene0Buttons] AppManager.Instance is null (PMMainScene not loaded?)");
            return;
        }

        // calls PMMainScene AppManager -> SlateSceneSwitcher
        AppManager.Instance.ShowSceneInSlate(sceneName);
    }
}
