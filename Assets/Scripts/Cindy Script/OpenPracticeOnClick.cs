using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class OpenPracticeOnClick : MonoBehaviour, IMixedRealityPointerHandler
{
    public PracticeSlateController controller; // drag SlateBlank here

    public void OnPointerClicked(MixedRealityPointerEventData eventData)
    {
        if (controller != null) controller.Show();
    }

    public void OnPointerDown(MixedRealityPointerEventData eventData) { }
    public void OnPointerUp(MixedRealityPointerEventData eventData) { }
    public void OnPointerDragged(MixedRealityPointerEventData eventData) { }
}
