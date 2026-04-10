using UnityEngine;
using UnityEngine.SceneManagement;

public class ModelBackLoader : MonoBehaviour
{
    public string targetSceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}