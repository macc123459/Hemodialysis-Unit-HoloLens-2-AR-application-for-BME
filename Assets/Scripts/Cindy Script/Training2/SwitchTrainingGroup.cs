using UnityEngine;

public class SwitchTrainingGroup : MonoBehaviour
{
    public GameObject currentGroup;
    public GameObject nextGroup;

    public void GoNext()
    {
        if (currentGroup != null)
            currentGroup.SetActive(false);

        if (nextGroup != null)
            nextGroup.SetActive(true);
    }
}