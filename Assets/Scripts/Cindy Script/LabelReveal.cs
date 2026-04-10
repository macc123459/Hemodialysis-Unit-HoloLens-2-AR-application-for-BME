using UnityEngine;
using TMPro;

public class LabelReveal : MonoBehaviour
{
    [SerializeField] private LineRenderer line;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float revealTime = 1.0f;
    [SerializeField] private Vector3 labelOffset = new Vector3(0.12f, 0.08f, 0f);

    private Transform anchor;
    private Camera cam;
    private Vector3 endPos;

    public void Setup(Transform anchorTransform, string label, Camera camera)
    {
        anchor = anchorTransform;
        cam = camera;
        if (text != null) text.text = label;

        Vector3 right = cam != null ? cam.transform.right : Vector3.right;
        Vector3 up = cam != null ? cam.transform.up : Vector3.up;
        endPos = anchor.position + right * labelOffset.x + up * labelOffset.y;

        if (text != null)
        {
            Color c = text.color;
            c.a = 0f;
            text.color = c;
        }

        if (line != null)
        {
            line.positionCount = 2;
            line.SetPosition(0, anchor.position);
            line.SetPosition(1, anchor.position);
        }

        StopAllCoroutines();
        StartCoroutine(Reveal());
    }

    private void Update()
    {
        if (anchor == null) return;

        if (line != null) line.SetPosition(0, anchor.position);

        if (cam != null)
        {
            Vector3 f = cam.transform.forward;
            f.y = 0f;
            if (f.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(f.normalized, Vector3.up);
        }
    }

    private System.Collections.IEnumerator Reveal()
    {
        float t = 0f;

        while (t < revealTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / revealTime);

            Vector3 p = Vector3.Lerp(anchor.position, endPos, k);

            if (line != null) line.SetPosition(1, p);

            if (text != null)
            {
                Color c = text.color;
                c.a = k;
                text.color = c;
            }

            yield return null;
        }

        if (line != null) line.SetPosition(1, endPos);

        if (text != null)
        {
            Color c = text.color;
            c.a = 1f;
            text.color = c;
        }
    }
}
