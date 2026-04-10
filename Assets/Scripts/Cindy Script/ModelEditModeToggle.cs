using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;
using Microsoft.MixedReality.Toolkit.UI.BoundsControl;

public class ModelEditModeToggle : MonoBehaviour
{
    [Header("Whole-model manipulation")]
    public ObjectManipulator objectManipulator;
    public BoundsControl boundsControl;

    private bool editMode = false;

    public void ToggleEditMode()
    {
        editMode = !editMode;

        if (objectManipulator != null)
            objectManipulator.enabled = editMode;

        if (boundsControl != null)
            boundsControl.enabled = editMode;
    }
}
