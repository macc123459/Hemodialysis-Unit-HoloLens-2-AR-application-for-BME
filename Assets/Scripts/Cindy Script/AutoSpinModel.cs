using UnityEngine;

public class AutoSpinModel : MonoBehaviour
{
    [Header("Spin Settings")]
    public Vector3 rotationAxis = Vector3.up;   
    public float spinSpeed = 20f;               
    public Space rotationSpace = Space.World;   

    void Update()
    {
        transform.Rotate(rotationAxis.normalized, spinSpeed * Time.deltaTime, rotationSpace);
    }
}