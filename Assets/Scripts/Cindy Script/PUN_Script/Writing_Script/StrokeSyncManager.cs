using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class StrokeSyncManager : MonoBehaviour, IOnEventCallback
{
    private const byte EVT_STROKE_CREATE = 1;
    private const byte EVT_STROKE_UNDO = 2;
    private const byte EVT_STROKE_CLEAR = 3;

    [Header("References")]
    public Transform annotationRoot;
    public GameObject strokePrefab;

    private readonly List<GameObject> receivedStrokes = new List<GameObject>();

    private void OnEnable()
    {
        PhotonNetwork.AddCallbackTarget(this);
    }

    private void OnDisable()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
    }

    public void SendCompletedStroke(Vector3[] worldPoints, float width)
    {
        if (!PhotonNetwork.InRoom) return;
        if (annotationRoot == null || worldPoints == null || worldPoints.Length < 2) return;

        // Convert to local points relative to AnnotationRoot
        float[] localData = new float[worldPoints.Length * 3];

        for (int i = 0; i < worldPoints.Length; i++)
        {
            Vector3 local = annotationRoot.InverseTransformPoint(worldPoints[i]);
            localData[i * 3 + 0] = local.x;
            localData[i * 3 + 1] = local.y;
            localData[i * 3 + 2] = local.z;
        }

        object[] payload = new object[] { localData, width };

        RaiseEventOptions options = new RaiseEventOptions
        {
            Receivers = ReceiverGroup.Others
        };

        PhotonNetwork.RaiseEvent(
            EVT_STROKE_CREATE,
            payload,
            options,
            SendOptions.SendReliable
        );
    }

    public void SendUndo()
    {
        if (!PhotonNetwork.InRoom) return;

        PhotonNetwork.RaiseEvent(
            EVT_STROKE_UNDO,
            null,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable
        );
    }

    public void SendClear()
    {
        if (!PhotonNetwork.InRoom) return;

        PhotonNetwork.RaiseEvent(
            EVT_STROKE_CLEAR,
            null,
            new RaiseEventOptions { Receivers = ReceiverGroup.Others },
            SendOptions.SendReliable
        );
    }

    public void OnEvent(EventData photonEvent)
    {
        switch (photonEvent.Code)
        {
            case EVT_STROKE_CREATE:
                HandleCreateStroke((object[])photonEvent.CustomData);
                break;

            case EVT_STROKE_UNDO:
                HandleUndo();
                break;

            case EVT_STROKE_CLEAR:
                HandleClear();
                break;
        }
    }

    private void HandleCreateStroke(object[] payload)
    {
        if (annotationRoot == null || strokePrefab == null) return;

        float[] localData = (float[])payload[0];
        float width = (float)payload[1];

        GameObject strokeObj = Instantiate(strokePrefab, Vector3.zero, Quaternion.identity);
        strokeObj.name = "RemoteStroke_" + System.DateTime.Now.Ticks;
        strokeObj.transform.SetParent(annotationRoot, true);

        LineRenderer lr = strokeObj.GetComponent<LineRenderer>();
        if (lr == null)
        {
            Destroy(strokeObj);
            return;
        }

        lr.useWorldSpace = true;
        lr.startWidth = width;
        lr.endWidth = width;

        int pointCount = localData.Length / 3;
        Vector3[] worldPoints = new Vector3[pointCount];

        for (int i = 0; i < pointCount; i++)
        {
            Vector3 local = new Vector3(
                localData[i * 3 + 0],
                localData[i * 3 + 1],
                localData[i * 3 + 2]
            );

            worldPoints[i] = annotationRoot.TransformPoint(local);
        }

        lr.positionCount = worldPoints.Length;
        lr.SetPositions(worldPoints);

        receivedStrokes.Add(strokeObj);
    }

    private void HandleUndo()
    {
        if (receivedStrokes.Count == 0) return;

        GameObject last = receivedStrokes[receivedStrokes.Count - 1];
        receivedStrokes.RemoveAt(receivedStrokes.Count - 1);

        if (last != null)
            Destroy(last);
    }

    private void HandleClear()
    {
        for (int i = receivedStrokes.Count - 1; i >= 0; i--)
        {
            if (receivedStrokes[i] != null)
                Destroy(receivedStrokes[i]);
        }

        receivedStrokes.Clear();
    }
}