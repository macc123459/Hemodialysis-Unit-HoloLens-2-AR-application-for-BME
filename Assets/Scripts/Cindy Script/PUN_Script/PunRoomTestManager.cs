using TMPro;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class PunRoomTestManager : MonoBehaviourPunCallbacks
{
    [Header("UI")]
    [SerializeField] private TMP_InputField roomCodeInput;
    [SerializeField] private TMP_Text statusText;

    [Header("Settings")]
    [SerializeField] private string defaultRoomCode = "ABC123";
    [SerializeField] private bool autoConnectOnStart = true;

    private void Start()
    {
        if (roomCodeInput != null && string.IsNullOrWhiteSpace(roomCodeInput.text))
            roomCodeInput.text = defaultRoomCode;

        if (autoConnectOnStart)
            ConnectToPhoton();

        UpdateStatus("Starting...");
    }

    public void ConnectToPhoton()
    {
        if (PhotonNetwork.IsConnected)
        {
            UpdateStatus("Already connected.");
            return;
        }

        PhotonNetwork.AutomaticallySyncScene = false;
        PhotonNetwork.GameVersion = "RoomTest_v1"; // keep same on both sides
        PhotonNetwork.ConnectUsingSettings();

        UpdateStatus("Connecting to Photon...");
    }

    public void JoinOrCreateRoom()
    {
        if (!PhotonNetwork.IsConnectedAndReady)
        {
            UpdateStatus("Not connected yet. Connecting...");
            ConnectToPhoton();
            return;
        }

        string roomCode = (roomCodeInput != null) ? roomCodeInput.text.Trim() : defaultRoomCode;
        if (string.IsNullOrEmpty(roomCode)) roomCode = defaultRoomCode;

        RoomOptions options = new RoomOptions
        {
            MaxPlayers = 2, // you can set 2 for test
            IsVisible = false, // not in public lobby
            IsOpen = true
        };

        PhotonNetwork.JoinOrCreateRoom(roomCode, options, TypedLobby.Default);
        UpdateStatus($"Joining/Creating room: {roomCode} ...");
    }

    public void LeaveRoom()
    {
        if (!PhotonNetwork.InRoom)
        {
            UpdateStatus("Not in a room.");
            return;
        }

        PhotonNetwork.LeaveRoom();
        UpdateStatus("Leaving room...");
    }

    private void UpdateStatus(string msg)
    {
        string extra = $"Connected: {PhotonNetwork.IsConnectedAndReady}\n" +
                       $"InRoom: {PhotonNetwork.InRoom}\n" +
                       $"Room: {(PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.Name : "-")}\n" +
                       $"Players: {(PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.PlayerCount.ToString() : "-")}\n" +
                       $"IsMaster: {PhotonNetwork.IsMasterClient}";

        if (statusText != null)
            statusText.text = msg + "\n\n" + extra;

        Debug.Log("[RoomTest] " + msg + " | " + extra.Replace("\n", " | "));
    }

    // --- PUN callbacks ---
    public override void OnConnectedToMaster()
    {
        UpdateStatus("Connected to Master.");
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        UpdateStatus("Disconnected: " + cause);
    }

    public override void OnJoinedRoom()
    {
        UpdateStatus("Joined Room OK.");
    }

    public override void OnLeftRoom()
    {
        UpdateStatus("Left Room.");
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdateStatus($"Player joined: {newPlayer.NickName} ({newPlayer.ActorNumber})");
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdateStatus($"Player left: {otherPlayer.NickName} ({otherPlayer.ActorNumber})");
    }
}
