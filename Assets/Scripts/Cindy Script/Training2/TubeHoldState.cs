using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;

public class TubeHoldState : MonoBehaviour
{
    public bool IsHeld { get; private set; }

    private ObjectManipulator manipulator;

    void Awake()
    {
        manipulator = GetComponent<ObjectManipulator>();
    }

    void OnEnable()
    {
        if (manipulator != null)
        {
            manipulator.OnManipulationStarted.AddListener(OnGrab);
            manipulator.OnManipulationEnded.AddListener(OnRelease);
        }
    }

    void OnDisable()
    {
        if (manipulator != null)
        {
            manipulator.OnManipulationStarted.RemoveListener(OnGrab);
            manipulator.OnManipulationEnded.RemoveListener(OnRelease);
        }
    }

    void OnGrab(ManipulationEventData data)
    {
        IsHeld = true;
    }

    void OnRelease(ManipulationEventData data)
    {
        IsHeld = false;
    }
}