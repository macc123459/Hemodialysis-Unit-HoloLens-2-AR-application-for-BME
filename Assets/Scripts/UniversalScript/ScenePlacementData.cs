using UnityEngine;

public static class ScenePlacementData
{
    // For menu/slate style content
    public static bool hasUiPose = false;
    public static Vector3 uiPosition;
    public static Quaternion uiRotation;

    // For model scene entry reference
    public static bool hasModelEntryPose = false;
    public static Vector3 modelEntryPosition;
    public static Quaternion modelEntryRotation;

    // For final aligned model placement
    public static bool hasModelAlignedPose = false;
    public static Vector3 modelAlignedPosition;
    public static Quaternion modelAlignedRotation;

    public static void SaveUiPose(Vector3 pos, Quaternion rot)
    {
        hasUiPose = true;
        uiPosition = pos;
        uiRotation = rot;
    }

    public static void SaveModelEntryPose(Vector3 pos, Quaternion rot)
    {
        hasModelEntryPose = true;
        modelEntryPosition = pos;
        modelEntryRotation = rot;
    }

    public static void SaveModelAlignedPose(Vector3 pos, Quaternion rot)
    {
        hasModelAlignedPose = true;
        modelAlignedPosition = pos;
        modelAlignedRotation = rot;
    }

    public static void ClearModelAlignedPose()
    {
        hasModelAlignedPose = false;
    }
}