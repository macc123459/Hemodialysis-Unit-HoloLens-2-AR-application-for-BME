using UnityEngine;
using Microsoft.MixedReality.Toolkit.Input;

public class FocusHighlighter : MonoBehaviour, IMixedRealityFocusHandler
{
    public Behaviour outline;

    void Awake()
    {
        if (outline != null) outline.enabled = false;
    }

    public void OnFocusEnter(FocusEventData eventData)
    {
        if (outline != null) outline.enabled = true;
    }

    public void OnFocusExit(FocusEventData eventData)
    {
        if (outline != null) outline.enabled = false;
    }
}

