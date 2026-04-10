using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;
using System.Collections;

public class CheckboxDelayedPopup : MonoBehaviour
{
    [Header("Checkbox")]
    [SerializeField] private Interactable checkbox;

    [Header("Object to show after checked")]
    [SerializeField] private GameObject targetParent;

    [Header("Delay")]
    [SerializeField] private float delaySeconds = 3f;

    private Coroutine popupRoutine;

    private void Awake()
    {
        if (checkbox == null)
            checkbox = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        if (checkbox != null)
            checkbox.OnClick.AddListener(OnCheckboxClicked);
    }

    private void OnDisable()
    {
        if (checkbox != null)
            checkbox.OnClick.RemoveListener(OnCheckboxClicked);
    }

    private void OnCheckboxClicked()
    {
        if (checkbox == null || targetParent == null)
            return;

        // Only trigger when checked
        if (checkbox.IsToggled)
        {
            if (popupRoutine != null)
                StopCoroutine(popupRoutine);

            popupRoutine = StartCoroutine(ShowAfterDelay());
        }
        else
        {
            // Optional: if unchecked, stop pending popup
            if (popupRoutine != null)
            {
                StopCoroutine(popupRoutine);
                popupRoutine = null;
            }
        }
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);
        targetParent.SetActive(true);
        popupRoutine = null;
    }
}