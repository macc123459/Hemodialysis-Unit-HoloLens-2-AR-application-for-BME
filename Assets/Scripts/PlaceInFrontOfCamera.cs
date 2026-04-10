using UnityEngine;

public class PlaceInFrontOfCamera : MonoBehaviour
{
    [SerializeField] private Transform targetCamera;
    [SerializeField] private float distance = 1.0f;
    [SerializeField] private float verticalOffset = -0.05f;
    [SerializeField] private bool faceCamera = true;

    private void Start()
    {
        if (targetCamera == null)
        {
            Camera cam = Camera.main;
            if (cam != null)
                targetCamera = cam.transform;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("PlaceInFrontOfCamera: no camera found.");
            return;
        }

        Vector3 forward = targetCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 targetPosition = targetCamera.position + forward * distance;
        targetPosition.y += verticalOffset;

        transform.position = targetPosition;

        if (faceCamera)
        {
            Vector3 lookDir = transform.position - targetCamera.position;
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(lookDir);
        }
    }
}