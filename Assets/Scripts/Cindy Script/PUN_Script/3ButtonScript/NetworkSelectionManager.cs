using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class NetworkSelectionManager : MonoBehaviourPun
{
    public static NetworkSelectionManager Instance { get; private set; }

    private int currentSelectedViewID = -1;

    private readonly List<int> strokeHistory = new List<int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"Duplicate NetworkSelectionManager found: {name}. Destroying duplicate.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void TrySelect(PhotonView pv)
    {
        if (pv == null) return;

        if (ModeManager.Instance != null && ModeManager.Instance.CurrentMode != InteractionMode.Highlight)
            return;

        int clickedID = pv.ViewID;
        int targetID = (clickedID == currentSelectedViewID) ? -1 : clickedID;

        photonView.RPC(nameof(RPC_SetSelectedViewID), RpcTarget.All, targetID);
    }

    [PunRPC]
    private void RPC_SetSelectedViewID(int newViewID)
    {
        // unselect old
        if (currentSelectedViewID != -1)
        {
            var oldPv = PhotonView.Find(currentSelectedViewID);
            if (oldPv != null)
            {
                var oldSel = oldPv.GetComponentInParent<NetworkSelectable>();
                if (oldSel != null) oldSel.SetSelected(false);
            }
        }

        currentSelectedViewID = newViewID;

        if (currentSelectedViewID == -1) return;

        var newPv = PhotonView.Find(currentSelectedViewID);
        if (newPv != null)
        {
            var newSel = newPv.GetComponentInParent<NetworkSelectable>();
            if (newSel != null) newSel.SetSelected(true);
        }
    }

    // History registration (called by StrokeNetwork after Commit)
    public void RegisterStroke(int viewId)
    {
        photonView.RPC(nameof(RPC_MasterRegisterStroke), RpcTarget.MasterClient, viewId);
    }

    [PunRPC]
    private void RPC_MasterRegisterStroke(int viewId)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (!strokeHistory.Contains(viewId))
            strokeHistory.Add(viewId);
    }

    // Btn_Undo: undo last stroke
    public void UndoLastStroke()
    {
        photonView.RPC(nameof(RPC_MasterUndoLast), RpcTarget.MasterClient);
    }

    [PunRPC]
    private void RPC_MasterUndoLast()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        while (strokeHistory.Count > 0)
        {
            int lastId = strokeHistory[strokeHistory.Count - 1];
            strokeHistory.RemoveAt(strokeHistory.Count - 1);

            var pv = PhotonView.Find(lastId);
            if (pv == null || pv.Owner == null) continue;

            RequestOwnerDestroy(lastId);

            // deselect all (optional)
            photonView.RPC(nameof(RPC_SetSelectedViewID), RpcTarget.All, -1);
            return;
        }
    }

    // Btn_DeleteAll: delete ALL strokes
    public void DeleteAllStrokes()
    {
        photonView.RPC(nameof(RPC_MasterDeleteAll), RpcTarget.MasterClient);
    }

    [PunRPC]
    private void RPC_MasterDeleteAll()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        var strokes = FindObjectsOfType<StrokeNetwork>();
        foreach (var s in strokes)
        {
            var pv = s.GetComponent<PhotonView>();
            if (pv != null && pv.Owner != null)
                RequestOwnerDestroy(pv.ViewID);
        }

        strokeHistory.Clear();
        photonView.RPC(nameof(RPC_SetSelectedViewID), RpcTarget.All, -1);
    }

    // Master asks owner to destroy

    private void RequestOwnerDestroy(int viewId)
    {
        var pv = PhotonView.Find(viewId);
        if (pv == null || pv.Owner == null) return;

        photonView.RPC(nameof(RPC_OwnerDestroyStroke), pv.Owner, viewId);
    }

    [PunRPC]
    private void RPC_OwnerDestroyStroke(int viewId)
    {
        var pv = PhotonView.Find(viewId);
        if (pv == null || !pv.IsMine) return;

        var stroke = pv.GetComponent<StrokeNetwork>();
        if (stroke != null) stroke.DeleteByOwner();
        else PhotonNetwork.Destroy(pv.gameObject);
    }
}
