using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class LabelTarget : MonoBehaviour, IMixedRealityPointerHandler
{
    [SerializeField] private OverviewLabelManager manager;
    [SerializeField] private string labelText = "Label";
    [SerializeField] private Transform anchorOverride;
    [SerializeField] private float highlightScale = 1.05f;

    private void Awake()
    {
        if (manager == null) manager = GetComponentInParent<OverviewLabelManager>();
        if (manager == null) manager = FindFirstObjectByType<OverviewLabelManager>();
    }

    public void OnPointerClicked(MixedRealityPointerEventData eventData)
    {
        if (manager == null) manager = FindFirstObjectByType<OverviewLabelManager>();
        if (manager == null) return;

        Transform anchor = anchorOverride != null ? anchorOverride : transform;
        manager.SelectPart(transform, anchor, labelText, highlightScale);

        eventData.Use();
    }

    public void OnPointerDown(MixedRealityPointerEventData eventData) { }
    public void OnPointerUp(MixedRealityPointerEventData eventData) { }
    public void OnPointerDragged(MixedRealityPointerEventData eventData) { }
}
