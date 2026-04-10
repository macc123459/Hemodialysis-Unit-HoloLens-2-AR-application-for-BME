using UnityEngine;
using TMPro;

public class CllickChange : MonoBehaviour
{
    public enum ActionType
    {
        LoadSlateScene,   // calls your SlateSceneSwitcher
        SetTMPText,       // updates a TMP_Text
        ShowHideObjects   // enable/disable GameObjects
    }

    [Header("Choose what this button does")]
    public ActionType action = ActionType.LoadSlateScene;

    [Header("A) Load Slate Scene (your existing system)")]
    public SlateSceneSwitcher slateSwitcher;   // drag your object that has SlateSceneSwitcher
    public string sceneName = "Scene0";        // the scene/page name you want to show

    [Header("B) Set TMP Text")]
    public TMP_Text targetText;                // drag the TextMeshProUGUI or TMP_Text here
    [TextArea] public string newText;

    [Header("C) Show / Hide Objects")]
    public GameObject[] showThese;
    public GameObject[] hideThese;

    // This is what you hook to MRTK OnClick
    public void Execute()
    {
        switch (action)
        {
            case ActionType.LoadSlateScene:
                if (slateSwitcher != null && !string.IsNullOrEmpty(sceneName))
                    slateSwitcher.ShowSceneInSlate(sceneName);
                break;

            case ActionType.SetTMPText:
                if (targetText != null)
                    targetText.text = newText;
                break;

            case ActionType.ShowHideObjects:
                if (showThese != null)
                    foreach (var go in showThese) if (go != null) go.SetActive(true);

                if (hideThese != null)
                    foreach (var go in hideThese) if (go != null) go.SetActive(false);
                break;
        }
    }
}