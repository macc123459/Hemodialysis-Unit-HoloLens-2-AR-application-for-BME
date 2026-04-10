using System.Collections;
using UnityEngine;

public class ModelFloorPlacer : MonoBehaviour
{
    public LayerMask spatialMeshLayer;
    public float forwardDistance = 1.0f;
    public float rightOffset = 0.0f;
    public float rayStartHeight = 2.0f;
    public float maxRayDistance = 5.0f;

    public float retryInterval = 0.5f;
    public float maxWaitSeconds = 8.0f;
    public float floorOffset = 0.05f;

    public bool fallbackToCameraWhenNoSavedPose = true;
    public bool reuseAlignedPoseIfAvailable = false;

    IEnumerator Start()
    {
        yield return null;

        if (reuseAlignedPoseIfAvailable && ScenePlacementData.hasModelAlignedPose)
        {
            transform.position = ScenePlacementData.modelAlignedPosition;
            transform.rotation = ScenePlacementData.modelAlignedRotation;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < maxWaitSeconds)
        {
            if (TryPlace())
                yield break;

            yield return new WaitForSeconds(retryInterval);
            elapsed += retryInterval;
        }

        Debug.LogWarning("ModelFloorPlacer: Failed to find floor within wait time.");
    }

    public bool TryPlace()
    {
        Vector3 refPos;
        Quaternion refRot;

        if (ScenePlacementData.hasModelEntryPose)
        {
            refPos = ScenePlacementData.modelEntryPosition;
            refRot = ScenePlacementData.modelEntryRotation;
        }
        else
        {
            if (!fallbackToCameraWhenNoSavedPose || Camera.main == null)
            {
                Debug.LogWarning("ModelFloorPlacer: No saved model entry pose found.");
                return false;
            }

            refPos = Camera.main.transform.position;
            refRot = Camera.main.transform.rotation;
        }

        Vector3 flatForward = refRot * Vector3.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f)
            flatForward = Vector3.forward;
        flatForward.Normalize();

        Vector3 flatRight = refRot * Vector3.right;
        flatRight.y = 0f;
        if (flatRight.sqrMagnitude < 0.0001f)
            flatRight = Vector3.right;
        flatRight.Normalize();

        Vector3 targetXZ = refPos + flatForward * forwardDistance + flatRight * rightOffset;
        Vector3 rayStart = targetXZ + Vector3.up * rayStartHeight;

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, maxRayDistance, spatialMeshLayer))
        {
            transform.position = hit.point + Vector3.up * floorOffset;

            Vector3 euler = refRot.eulerAngles;
            transform.rotation = Quaternion.Euler(0f, euler.y, 0f);

            ScenePlacementData.SaveModelAlignedPose(transform.position, transform.rotation);
            return true;
        }

        return false;
    }
}