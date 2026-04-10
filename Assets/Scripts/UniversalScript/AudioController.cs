using UnityEngine;

public class AudioController : MonoBehaviour
{


    public void StartAudio()
    {
        gameObject.SetActive(true);
    }

    public void TerminateAudio()
    {
        gameObject.SetActive(false);
    }
}
