using System.Collections;
using UnityEngine;
using TMPro;

public class Popwindow : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject PopObject;
    [SerializeField] private TMP_Text Message;
    [SerializeField] private TMP_Text TechnicianText;

    private bool isTerminating = false;
   
    public void Pop()
    {
        if (PopObject != null)
        {
            PopObject.SetActive(true);
            if (TechnicianText != null)
            {
                TechnicianText.gameObject.SetActive(true);
            }
            Debug.Log("CallingInterface is activated");
        }
        else
        {
            Debug.LogWarning("PopObject is not assigned.");
        }
    }

    public void TerminateCall()
    {
        if (!isTerminating)
        {
            StartCoroutine(TerminateCallRoutine());
        }
    }

    private IEnumerator TerminateCallRoutine()
    {
        isTerminating = true;
        Debug.Log("Call connection terminated");
        if (Message != null)
        {
            Message.gameObject.SetActive(true);
            Message.text = "End call";
        }
        yield return new WaitForSeconds(2f);
        ClosePop();
        if (Message != null)
        {
            Message.gameObject.SetActive(false);
        }
        isTerminating = false;
    }
    private void ClosePop()
    {
        if (PopObject != null)
        {
            PopObject.SetActive(false);
            Debug.Log("CallingInterface is deactivated");
        }
        else
        {
            Debug.LogWarning("PopObject is not assigned.");
        }
    }
}
