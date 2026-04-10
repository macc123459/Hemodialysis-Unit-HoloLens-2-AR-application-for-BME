public static class ScanSessionData
{
    public static string LastScannedText = "";
    public static bool OpenWebPanelOnReturn = false;

    public static void Clear()
    {
        LastScannedText = "";
        OpenWebPanelOnReturn = false;
    }
}