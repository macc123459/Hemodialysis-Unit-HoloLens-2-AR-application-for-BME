using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    // Start is called before the first frame update
    public string sceneName;

    public void GoBack()
    {
        SceneManager.LoadScene(sceneName);
    }

}
