using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class OutlineOnFocusOnly : MonoBehaviour, IMixedRealityFocusHandler
{
    private Outline[] outlines;

    private void Awake()
    {
        outlines = GetComponentsInChildren<Outline>(true);
        Set(false);
    }

    private void Set(bool on)
    {
        foreach (var o in outlines)
            if (o) o.enabled = on;
    }

    public void OnFocusEnter(FocusEventData eventData) => Set(true);
    public void OnFocusExit(FocusEventData eventData) => Set(false);
}
