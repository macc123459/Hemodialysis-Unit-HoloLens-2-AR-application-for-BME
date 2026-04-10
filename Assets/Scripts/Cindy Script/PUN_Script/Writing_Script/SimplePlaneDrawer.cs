using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SimplePlaneDrawer : MonoBehaviour
{
    [Header("References")]
    public Camera drawCamera;
    public Transform annotationRoot;
    public GameObject strokePrefab;
    public StrokeSyncManager strokeSyncManager;

    [Header("Drawing")]
    public LayerMask drawSurfaceMask;
    public float minPointDistance = 0.005f;

    private LineRenderer currentLine;
    private readonly List<Vector3> points = new List<Vector3>();
    private readonly List<GameObject> spawnedStrokes = new List<GameObject>();

    void Update()
    {
        if (ModeManager.Instance == null) return;
        if (ModeManager.Instance.CurrentMode != InteractionMode.Write) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            TryStartStroke();
        }
        else if (Input.GetMouseButton(0) && currentLine != null)
        {
            TryAddPoint();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            EndStroke();
        }
    }

    void TryStartStroke()
    {
        if (strokePrefab == null || annotationRoot == null || drawCamera == null) return;

        Ray ray = drawCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 200f, drawSurfaceMask))
        {
            GameObject strokeObj = Instantiate(strokePrefab, Vector3.zero, Quaternion.identity);
            strokeObj.name = "Stroke_" + System.DateTime.Now.Ticks;
            strokeObj.transform.SetParent(annotationRoot, true);

            spawnedStrokes.Add(strokeObj);

            currentLine = strokeObj.GetComponent<LineRenderer>();
            if (currentLine == null) return;

            currentLine.useWorldSpace = true;
            currentLine.positionCount = 0;

            points.Clear();
            AddPoint(hit.point);
        }
    }

    void TryAddPoint()
    {
        Ray ray = drawCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 200f, drawSurfaceMask))
        {
            AddPoint(hit.point);
        }
    }

    void AddPoint(Vector3 worldPoint)
    {
        if (currentLine == null) return;

        if (points.Count > 0)
        {
            float dist = Vector3.Distance(points[points.Count - 1], worldPoint);
            if (dist < minPointDistance) return;
        }

        points.Add(worldPoint);
        currentLine.positionCount = points.Count;
        currentLine.SetPositions(points.ToArray());
    }

    void EndStroke()
    {
        if (currentLine != null && points.Count >= 2 && strokeSyncManager != null)
        {
            strokeSyncManager.SendCompletedStroke(points.ToArray(), currentLine.startWidth);
        }

        currentLine = null;
        points.Clear();
    }

    public void UndoLastStroke()
    {
        if (spawnedStrokes.Count == 0) return;

        GameObject last = spawnedStrokes[spawnedStrokes.Count - 1];
        spawnedStrokes.RemoveAt(spawnedStrokes.Count - 1);

        if (last != null)
            Destroy(last);

        if (strokeSyncManager != null)
            strokeSyncManager.SendUndo();
    }

    public void DeleteAllStrokes()
    {
        for (int i = spawnedStrokes.Count - 1; i >= 0; i--)
        {
            if (spawnedStrokes[i] != null)
                Destroy(spawnedStrokes[i]);
        }

        spawnedStrokes.Clear();
        currentLine = null;
        points.Clear();

        if (strokeSyncManager != null)
            strokeSyncManager.SendClear();
    }
}