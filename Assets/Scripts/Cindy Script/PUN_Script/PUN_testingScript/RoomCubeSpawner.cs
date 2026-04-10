using UnityEngine;
using Photon.Pun;

public class RoomCubeSpawner : MonoBehaviourPunCallbacks
{
    [SerializeField] private string cubePrefabName = "PhotonPrefabs/NetCube";
    [SerializeField] private Vector3 spawnPos = new Vector3(0, 1, 2);

    private static bool spawned = false;

    public override void OnJoinedRoom()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (spawned) return;

        PhotonNetwork.Instantiate(cubePrefabName, spawnPos, Quaternion.identity);
        spawned = true;
    }
}
