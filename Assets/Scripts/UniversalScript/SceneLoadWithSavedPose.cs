/*
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadWithSavedPose : MonoBehaviour
{
    public string targetSceneName;
    public Transform placementReference;   // drag MenuAnchor or MainSlate here

    public void LoadScene()
    {
        if (placementReference != null)
        {
            ScenePlacementData.referencePosition = placementReference.position;
            ScenePlacementData.referenceRotation = placementReference.rotation;
            ScenePlacementData.hasReference = true;
        }
        else
        {
            Debug.LogWarning("SceneLoadWithSavedPose: placementReference is null.");
            ScenePlacementData.hasReference = false;
        }

        SceneManager.LoadScene(targetSceneName);
    }
}
*/