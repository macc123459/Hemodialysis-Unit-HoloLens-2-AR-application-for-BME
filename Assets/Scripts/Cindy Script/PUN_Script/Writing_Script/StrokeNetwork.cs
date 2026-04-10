using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(PhotonView))]
public class StrokeNetwork : MonoBehaviourPun
{
    [Header("Stroke Settings")]
    public float minPointDistance = 0.01f;
    public float width = 0.005f;

    private LineRenderer lr;
    private readonly List<Vector3> points = new List<Vector3>();
    private MeshCollider meshCol;

    private bool committed = false;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.startWidth = width;
        lr.endWidth = width;

        meshCol = GetComponent<MeshCollider>();
        if (meshCol == null) meshCol = gameObject.AddComponent<MeshCollider>();
    }

    public bool TryAddPoint(Vector3 worldPos)
    {
        if (committed) return false;

        if (points.Count > 0 && Vector3.Distance(points[^1], worldPos) < minPointDistance)
            return false;

        points.Add(worldPos);
        lr.positionCount = points.Count;
        lr.SetPosition(points.Count - 1, worldPos);
        return true;
    }

    public void CommitStroke()
    {
        if (!photonView.IsMine) return;
        if (points.Count < 2) return;

        committed = true;

        // ✅ AllBuffered：晚加入的人都會見到畫線
        photonView.RPC(nameof(RPC_SetStrokePoints), RpcTarget.AllBuffered, ToFloatArray(points));

        // ✅ Commit 後先 Register，Undo 唔會刪到半成品
        if (NetworkSelectionManager.Instance != null)
            NetworkSelectionManager.Instance.RegisterStroke(photonView.ViewID);
    }

    [PunRPC]
    private void RPC_SetStrokePoints(float[] packed)
    {
        points.Clear();
        for (int i = 0; i < packed.Length; i += 3)
            points.Add(new Vector3(packed[i], packed[i + 1], packed[i + 2]));

        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());

        committed = true;
        RebuildCollider();
    }

    private void RebuildCollider()
    {
        var mesh = new Mesh();
        lr.BakeMesh(mesh, true);
        meshCol.sharedMesh = null;
        meshCol.sharedMesh = mesh;
    }

    private float[] ToFloatArray(List<Vector3> pts)
    {
        var arr = new float[pts.Count * 3];
        for (int i = 0; i < pts.Count; i++)
        {
            arr[i * 3] = pts[i].x;
            arr[i * 3 + 1] = pts[i].y;
            arr[i * 3 + 2] = pts[i].z;
        }
        return arr;
    }

    public void DeleteByOwner()
    {
        if (!photonView.IsMine) return;

        PhotonNetwork.RemoveRPCs(photonView);

        PhotonNetwork.Destroy(gameObject);
    }
}
