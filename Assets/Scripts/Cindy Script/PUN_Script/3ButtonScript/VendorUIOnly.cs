using UnityEngine;

public class VendorUIOnly : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_WSA && !UNITY_EDITOR
        // HoloLens/UWP build¡GÁôÂÃ¦¹ª«¥ó¡]UI¡^
        gameObject.SetActive(false);
#endif
    }
}
