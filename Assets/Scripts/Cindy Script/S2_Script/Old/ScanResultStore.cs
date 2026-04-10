using UnityEngine;

public static class ScanResultStore
{
    public static string PendingUrl = "";
    public static bool HasPendingUrl => !string.IsNullOrEmpty(PendingUrl);

    public static void SetUrl(string url)
    {
        PendingUrl = url;
    }

    public static string ConsumeUrl()
    {
        string url = PendingUrl;
        PendingUrl = "";
        return url;
    }

    public static void Clear()
    {
        PendingUrl = "";
    }
}