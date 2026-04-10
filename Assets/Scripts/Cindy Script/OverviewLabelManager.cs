using UnityEngine;

public class OverviewLabelManager : MonoBehaviour
{
    [SerializeField] public Transform modelPivot;
    [SerializeField] public GameObject labelPrefab;
    [SerializeField] public Camera mainCamera;
    [SerializeField] public float highlightScaleDefault = 1.05f;
    [SerializeField] public float faceYawOffsetDegrees = 0f;

    private Transform currentTarget;
    private Vector3 currentOriginalScale;
    private GameObject currentLabel;
    private bool snappedOnce = false;

    public void SelectPart(Transform partTransform, Transform anchor, string labelText, float highlightScale)
    {
        Highlight(partTransform, highlightScale <= 0f ? highlightScaleDefault : highlightScale);
        ShowLabel(anchor != null ? anchor : partTransform, labelText);
    }

    public void ResetSnap()
    {
        snappedOnce = false;
    }

    private void Highlight(Transform t, float scaleMul)
    {
        if (currentTarget != null)
            currentTarget.localScale = currentOriginalScale;

        currentTarget = t;
        currentOriginalScale = t.localScale;
        t.localScale = currentOriginalScale * scaleMul;
    }

    private void ShowLabel(Transform anchor, string labelText)
    {
        if (labelPrefab == null) return;
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;

        if (currentLabel != null)
            Destroy(currentLabel);

        currentLabel = Instantiate(labelPrefab);
        var lr = currentLabel.GetComponent<LabelReveal>();
        if (lr != null)
            lr.Setup(anchor, labelText, mainCamera);
    }
}
