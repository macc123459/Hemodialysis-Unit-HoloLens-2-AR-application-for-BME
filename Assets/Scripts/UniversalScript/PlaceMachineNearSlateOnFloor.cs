using System.Collections;
using UnityEngine;

public class PlaceMachineNearSlateOnFloor : MonoBehaviour
{
    [Header("Reference")]
    public Transform referenceTransform;   // MenuAnchor or MainSlate root
    public LayerMask spatialMeshLayer;     // Spatial Awareness layer

    [Header("Offset from reference")]
    public float forwardDistance = 1.5f;   // how far in front of slate
    public float rightOffset = 0.0f;       // shift to right/left if needed
    public float rayStartHeight = 2.0f;    // start ray above target point
    public float maxRayDistance = 5.0f;

    [Header("Rotation")]
    public bool faceSameYawAsReference = true;

    IEnumerator Start()
    {
        // Wait a little so camera, slate, and spatial mesh can initialize
        yield return null;
        yield return null;

        TryPlace();
    }

    public void TryPlace()
    {
        if (referenceTransform == null) return;

        // Use slate forward only on horizontal plane
        Vector3 flatForward = referenceTransform.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f)
        {
            flatForward = Vector3.forward;
        }
        flatForward.Normalize();

        Vector3 flatRight = referenceTransform.right;
        flatRight.y = 0f;
        flatRight.Normalize();

        // Desired horizontal target near the slate
        Vector3 targetXZ =
            referenceTransform.position +
            flatForward * forwardDistance +
            flatRight * rightOffset;

        // Raycast downward onto spatial mesh
        Vector3 rayStart = targetXZ + Vector3.up * rayStartHeight;

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, maxRayDistance, spatialMeshLayer))
        {
            // PlacementRoot must already be the bottom contact point
            transform.position = hit.point;

            if (faceSameYawAsReference)
            {
                Vector3 euler = referenceTransform.eulerAngles;
                transform.rotation = Quaternion.Euler(0f, euler.y, 0f);
            }
        }
        else
        {
            Debug.LogWarning("No floor hit found on spatial mesh.");
        }
    }
}