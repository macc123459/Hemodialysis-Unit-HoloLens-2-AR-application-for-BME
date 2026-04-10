using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class AssignCanvasEventCamera : MonoBehaviour
{
    IEnumerator Start()
    {
        Canvas canvas = GetComponent<Canvas>();

        while (Camera.main == null)
        {
            yield return null;
        }

        if (canvas.renderMode == RenderMode.WorldSpace)
        {
            canvas.worldCamera = Camera.main;
        }
    }
}