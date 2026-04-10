using UnityEngine;

public class Hiding : MonoBehaviour
{ 

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
