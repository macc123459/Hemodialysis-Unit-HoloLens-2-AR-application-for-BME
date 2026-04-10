/*
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad2 : MonoBehaviour
{
    [Header("Scene Load")]
    public string targetSceneName;

    [Header("Reference to save before loading")]
    public Transform placementReference;   // drag MenuAnchor or MainSlate here

    public void Load()
    {
        if (placementReference != null)
        {
            ScenePlacementData.referencePosition = placementReference.position;
            ScenePlacementData.referenceRotation = placementReference.rotation;
            ScenePlacementData.hasReference = true;
        }
        else
        {
            ScenePlacementData.hasReference = false;
            Debug.LogWarning("SceneLoadButton: placementReference is not assigned.");
        }

        SceneManager.LoadScene(targetSceneName);
    
*/