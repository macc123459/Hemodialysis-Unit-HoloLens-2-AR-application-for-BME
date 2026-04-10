using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class RoomStatusDisplayManager : MonoBehaviourPunCallbacks
{
    [Header("Text Targets")]
    [SerializeField] private TMP_Text[] statusTexts;

    [Header("Options")]
    [SerializeField] private bool showDetails = true;

    private string extraStatus = "Starting...";

    private void Start()
    {
        RefreshStatus();
    }

    public void SetCustomStatus(string message)
    {
        extraStatus = message;
        RefreshStatus();
    }

    public void ClearCustomStatus()
    {
        extraStatus = "";
        RefreshStatus();
    }

    public override void OnConnected()
    {
        extraStatus = "Connected to Photon.";
        RefreshStatus();
    }

    public override void OnConnectedToMaster()
    {
        extraStatus = "Connected to Master.";
        RefreshStatus();
    }

    public override void OnJoinedLobby()
    {
        extraStatus = "Joined Lobby.";
        RefreshStatus();
    }

    public override void OnJoinedRoom()
    {
        extraStatus = "Joined Room.";
        RefreshStatus();
    }

    public override void OnLeftRoom()
    {
        extraStatus = "Left Room.";
        RefreshStatus();
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        extraStatus = $"Disconnected: {cause}";
        RefreshStatus();
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        extraStatus = $"Join failed: {message}";
        RefreshStatus();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        extraStatus = $"Create failed: {message}";
        RefreshStatus();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        RefreshStatus();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        RefreshStatus();
    }

    public void RefreshStatus()
    {
        string text = BuildStatusText();

        if (statusTexts == null) return;

        foreach (TMP_Text t in statusTexts)
        {
            if (t != null)
                t.text = text;
        }
    }

    private string BuildStatusText()
    {
        if (!showDetails)
            return string.IsNullOrEmpty(extraStatus) ? "Ready." : extraStatus;

        string roomName = PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.Name : "-";
        int players = PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.PlayerCount : 0;

        return
            $"{extraStatus}\n\n" +
            $"Connected: {PhotonNetwork.IsConnected}\n" +
            $"InRoom: {PhotonNetwork.InRoom}\n" +
            $"Room: {roomName}\n" +
            $"Players: {players}\n" +
            $"IsMaster: {PhotonNetwork.IsMasterClient}";
    }
}