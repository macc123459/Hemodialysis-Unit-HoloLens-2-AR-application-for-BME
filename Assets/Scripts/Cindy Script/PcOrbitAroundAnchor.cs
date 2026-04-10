using UnityEngine;

public class PcOrbitAroundAnchor : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform orbitAnchor;
    [SerializeField] private float stepDegrees = 90f;
    [SerializeField] private bool keepLevel = true;

    public void RotateRight90()
    {
        RotateBy(stepDegrees);
    }

    public void RotateLeft90()
    {
        RotateBy(-stepDegrees);
    }

    private void RotateBy(float degrees)
    {
        if (targetCamera == null || orbitAnchor == null) return;

        Transform camT = targetCamera.transform;

        // Rotate the camera around the anchor point using world up
        camT.RotateAround(orbitAnchor.position, Vector3.up, degrees);

        // Make the camera face the anchor again
        Vector3 lookTarget = orbitAnchor.position;

        if (keepLevel)
        {
            // Keep camera level by ignoring vertical tilt in forward direction
            Vector3 flatDir = lookTarget - camT.position;
            flatDir.y = 0f;

            if (flatDir.sqrMagnitude > 0.0001f)
            {
                Quaternion yawOnly = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
                camT.rotation = yawOnly;
            }
        }
        else
        {
            camT.LookAt(lookTarget);
        }
    }
}