using UnityEngine;

public class PlaceRootOnFloor : MonoBehaviour
{
    public LayerMask floorLayer;
    public float rayStartHeight = 2.0f;
    public float maxDistance = 5.0f;

    public void PlaceOnFloor(Vector3 desiredXZ)
    {
        Vector3 rayStart = new Vector3(desiredXZ.x, desiredXZ.y + rayStartHeight, desiredXZ.z);

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, maxDistance, floorLayer))
        {
            transform.position = hit.point;

            // Keep upright; only use current yaw if wanted
            Vector3 euler = transform.eulerAngles;
            transform.rotation = Quaternion.Euler(0f, euler.y, 0f);
        }
    }
}