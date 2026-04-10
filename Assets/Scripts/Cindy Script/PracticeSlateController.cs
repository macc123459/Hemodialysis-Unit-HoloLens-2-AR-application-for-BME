using UnityEngine;

public class PracticeSlateController : MonoBehaviour
{

    private void Awake()
    {
        gameObject.SetActive(false); // start hidden
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
