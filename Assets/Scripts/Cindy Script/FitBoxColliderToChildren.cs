using UnityEngine;

[ExecuteAlways]
public class FitBoxColliderToChildren : MonoBehaviour
{
    public bool fitNow;

    void Update()
    {
        if (!fitNow) return;
        fitNow = false;

        var rends = GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return;

        Bounds b = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);

        var box = GetComponent<BoxCollider>();
        if (!box) box = gameObject.AddComponent<BoxCollider>();

        Vector3 localCenter = transform.InverseTransformPoint(b.center);
        Vector3 localSize = transform.InverseTransformVector(b.size);
        localSize = new Vector3(Mathf.Abs(localSize.x), Mathf.Abs(localSize.y), Mathf.Abs(localSize.z));

        box.center = localCenter;
        box.size = localSize;
    }
}
