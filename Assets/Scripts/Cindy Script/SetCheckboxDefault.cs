using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;

public class SetCheckboxDefault : MonoBehaviour
{
    [SerializeField] private Interactable checkbox;
    [SerializeField] private bool startChecked = true;

    private void Start()
    {
        if (checkbox != null)
        {
            checkbox.IsToggled = startChecked;
        }
    }
    
}