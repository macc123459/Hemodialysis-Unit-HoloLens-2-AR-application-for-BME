/*
using System.Collections;
using UnityEngine;

public class ApplySavedPoseOrPlaceInFront : MonoBehaviour
{
    public float distance = 0.6f;
    public float verticalOffset = -0.1f;
    public bool flipY180 = true;

    IEnumerator Start()
    {
        yield return null;

        // First priority: use aligned pose if available
        if (ScenePlacementData.hasAlignedPose)
        {
            transform.position = ScenePlacementData.alignedPosition;
            transform.rotation = ScenePlacementData.alignedRotation;
            yield break;
        }

        // Second priority: use saved reference pose
        if (ScenePlacementData.hasReference)
        {
            transform.position = ScenePlacementData.referencePosition;
            transform.rotation = ScenePlacementData.referenceRotation;
            yield break;
        }

        // Fallback: place in front of camera
        if (Camera.main == null) yield break;

        Transform cam = Camera.main.transform;

        Vector3 forward = cam.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
        {
            forward = Vector3.forward;
        }
        forward.Normalize();

        transform.position = cam.position + forward * distance + Vector3.up * verticalOffset;

        Vector3 toCamera = cam.position - transform.position;
        toCamera.y = 0f;

        if (toCamera.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
        }

        if (flipY180)
        {
            transform.Rotate(0f, 180f, 0f, Space.Self);
        }
    }
}
*/