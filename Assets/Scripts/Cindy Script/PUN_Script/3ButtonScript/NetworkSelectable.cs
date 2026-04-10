using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class NetworkSelectable : MonoBehaviourPun
{
    private MouseHoverHighlight hl;

    private void Awake()
    {
        hl = GetComponentInChildren<MouseHoverHighlight>(true);
        if (hl == null) hl = GetComponent<MouseHoverHighlight>();
    }

    public void SetSelected(bool on)
    {
        if (hl != null) hl.SetSelected(on);
    }
}
