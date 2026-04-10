using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MouseHoverHighlight : MonoBehaviour
{
    [Header("Colors")]
    public Color hoverColor = new Color(0.4f, 0.9f, 1f, 1f); // ²LÂÅ
    public Color selectedColor = Color.yellow;               // ¶À¦â

    private Renderer[] renderers;
    private MaterialPropertyBlock mpb;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProp = Shader.PropertyToID("_Color");

    private bool isHover = false;
    private bool isSelected = false;

    private readonly Dictionary<Renderer, Color> originalColors = new Dictionary<Renderer, Color>();

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        mpb = new MaterialPropertyBlock();
        CacheOriginalColors();
        Apply();
    }

    private void CacheOriginalColors()
    {
        originalColors.Clear();

        foreach (var r in renderers)
        {
            if (r == null || r.sharedMaterial == null) continue;

            if (r.sharedMaterial.HasProperty(BaseColor))
                originalColors[r] = r.sharedMaterial.GetColor(BaseColor);
            else if (r.sharedMaterial.HasProperty(ColorProp))
                originalColors[r] = r.sharedMaterial.GetColor(ColorProp);
            else
                originalColors[r] = Color.white;
        }
    }

    public void SetHover(bool on)
    {
        isHover = on;
        Apply();
    }

    public void SetSelected(bool on)
    {
        isSelected = on;
        Apply();
    }

    private void Apply()
    {
        foreach (var r in renderers)
        {
            if (r == null || r.sharedMaterial == null) continue;

            r.GetPropertyBlock(mpb);

            Color targetColor = originalColors.ContainsKey(r) ? originalColors[r] : Color.white;

            if (isSelected)
                targetColor = selectedColor;
            else if (isHover)
                targetColor = hoverColor;

            if (r.sharedMaterial.HasProperty(BaseColor))
                mpb.SetColor(BaseColor, targetColor);
            else if (r.sharedMaterial.HasProperty(ColorProp))
                mpb.SetColor(ColorProp, targetColor);

            r.SetPropertyBlock(mpb);
        }
    }
}