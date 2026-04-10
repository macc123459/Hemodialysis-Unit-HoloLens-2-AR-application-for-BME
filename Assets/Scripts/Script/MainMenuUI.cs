using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    //Called by the Start Botton
    public void OnToModelBottonPressed()
    {
        //Replace "ModelScene" with the exact name of your 3D model scene
        SceneManager.LoadScene("ModelScene");
    }
    public void OnToScannerBottonPressed()
    {
        //Replace "ModelScene" with the exact name of your 3D model scene
        SceneManager.LoadScene("ScanScene");
    }
}
