using UnityEngine;

public class KeepSlateUpright : MonoBehaviour
{
    [SerializeField] private bool lockX = true;
    [SerializeField] private bool lockZ = true;

    private void LateUpdate()
    {
        Vector3 euler = transform.eulerAngles;

        float x = lockX ? 0f : euler.x;
        float y = euler.y;
        float z = lockZ ? 0f : euler.z;

        transform.rotation = Quaternion.Euler(x, y, z);
    }
}