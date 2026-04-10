using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenScannerButton : MonoBehaviour
{
    [SerializeField] private string scannerSceneName = "S2_ScanScene";

    public void OpenScannerScene()
    {
        SceneManager.LoadScene(scannerSceneName);
    }
}