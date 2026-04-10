using TMPro;
using UnityEngine;

public class ModeManager : MonoBehaviour
{
    public static ModeManager Instance { get; private set; }

    [Header("Current Mode")]
    public InteractionMode CurrentMode = InteractionMode.Highlight;

    [Header("UI")]
    [SerializeField] private TMP_Text modeStatusText;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        RefreshStatus();
    }

    public void SetHighlightMode()
    {
        CurrentMode = InteractionMode.Highlight;
        RefreshStatus();
    }

    public void SetMoveMode()
    {
        CurrentMode = InteractionMode.Move;
        RefreshStatus();
    }

    public void SetWriteMode()
    {
        CurrentMode = InteractionMode.Write;
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        if (modeStatusText != null)
            modeStatusText.text = $"Mode: {CurrentMode}";
    }
}
