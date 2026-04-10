using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using ZXing;
using ZXing.Common;

public class ScanSceneUI : MonoBehaviour
{
    [Header("UI References")]
    public RawImage cameraPreview;
    public AspectRatioFitter previewAspectFitter;
    public RectTransform scanBoxRect;

    public Text textResolution;   // show camera width x height
    public Text statusText;       // show scan status only

    public Button confirmButton;
    public Button openDirectButton;
    public Button rescanButton;

    [Header("Scene Settings")]
    public string homeSceneName = "S1_WelcomePage";

    [Header("Scan Settings")]
    public float scanInterval = 0.3f;
    [Range(0.2f, 0.9f)]
    public float scanAreaPercent = 0.75f;
    public float scanBoxSize = 450f;

    [Header("Scan Frame")]
    public Image topLine;
    public Image bottomLine;
    public Image leftLine;
    public Image rightLine;

    public Color scanningColor = Color.yellow;
    public Color successColor = Color.green;

    private WebCamTexture webCamTexture;
    private IBarcodeReader barcodeReader;
    private float nextScanTime;
    private bool hasScanned = false;
    private string lastScannedText = "";
    private bool cameraReady = false;

    private void Awake()
    {
        Debug.Log("ScanSceneUI Awake");

        barcodeReader = new BarcodeReader
        {
            AutoRotate = true,
            TryInverted = true,
            Options = new DecodingOptions
            {
                TryHarder = true,
                PossibleFormats = new List<BarcodeFormat>
                {
                    BarcodeFormat.QR_CODE,
                    BarcodeFormat.CODE_128,
                    BarcodeFormat.CODE_39,
                    BarcodeFormat.EAN_13,
                    BarcodeFormat.EAN_8,
                    BarcodeFormat.UPC_A,
                    BarcodeFormat.UPC_E,
                    BarcodeFormat.ITF,
                    BarcodeFormat.CODABAR,
                    BarcodeFormat.PDF_417,
                    BarcodeFormat.DATA_MATRIX,
                    BarcodeFormat.AZTEC
                }
            }
        };
    }

    private void Start()
    {
        Debug.Log("ScanSceneUI Start");

        if (scanBoxRect != null)
        {
            scanBoxRect.anchorMin = new Vector2(0.5f, 0.5f);
            scanBoxRect.anchorMax = new Vector2(0.5f, 0.5f);
            scanBoxRect.pivot = new Vector2(0.5f, 0.5f);
            scanBoxRect.anchoredPosition = Vector2.zero;
            scanBoxRect.sizeDelta = new Vector2(scanBoxSize, scanBoxSize);
        }

        ResetScanStateUIOnly();
        SetFrameColor(scanningColor);

        StartCoroutine(StartCameraRoutine());
    }

    private IEnumerator StartCameraRoutine()
    {
        UpdateStatus("Starting camera...");
        UpdateResolutionText("-");

        yield return null;
        yield return new WaitForSeconds(0.2f);

        StartCamera();

        if (webCamTexture == null)
            yield break;

        float timeout = 8f;
        float timer = 0f;

        while (timer < timeout)
        {
            if (webCamTexture.didUpdateThisFrame && webCamTexture.width > 32 && webCamTexture.height > 32)
            {
                cameraReady = true;
                Debug.Log($"Camera ready: {webCamTexture.width} x {webCamTexture.height}");

                UpdateResolutionText($"{webCamTexture.width} x {webCamTexture.height}");
                UpdateStatus("No code detected yet");

                UpdatePreviewLayout();
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        Debug.LogWarning("Camera started but no valid frame arrived.");
        UpdateStatus("Camera opened, but no frame received.");
    }

    private void StartCamera()
    {
        Debug.Log("StartCamera called");

        StopCamera();

        if (cameraPreview == null)
        {
            Debug.LogError("CameraPreview is not assigned!");
            UpdateStatus("Camera preview not assigned.");
            return;
        }

        if (WebCamTexture.devices == null || WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No webcam devices found.");
            UpdateStatus("No camera found.");
            return;
        }

        foreach (var device in WebCamTexture.devices)
            Debug.Log("Found camera: " + device.name);

        string deviceName = WebCamTexture.devices[0].name;

        // You can tune this later for HoloLens performance
        webCamTexture = new WebCamTexture(deviceName, 1280, 720, 30);

        cameraPreview.texture = webCamTexture;
        cameraPreview.color = Color.white;
        cameraPreview.uvRect = new Rect(0, 0, 1, 1);

        webCamTexture.Play();

        Debug.Log("Camera play requested: " + deviceName);
    }

    private void Update()
    {
        if (webCamTexture != null && webCamTexture.isPlaying && cameraReady)
        {
            UpdatePreviewLayout();

            if (webCamTexture.width > 32 && webCamTexture.height > 32)
                UpdateResolutionText($"{webCamTexture.width} x {webCamTexture.height}");
        }

        if (hasScanned)
            return;

        if (webCamTexture == null || !webCamTexture.isPlaying || !cameraReady)
            return;

        if (Time.time < nextScanTime)
            return;

        if (webCamTexture.width <= 32 || webCamTexture.height <= 32)
            return;

        nextScanTime = Time.time + scanInterval;
        TryScanCenterArea();
    }

    private void UpdatePreviewLayout()
    {
        if (webCamTexture == null || cameraPreview == null)
            return;

        int w = webCamTexture.width;
        int h = webCamTexture.height;

        if (w <= 0 || h <= 0)
            return;

        if (previewAspectFitter != null)
        {
            float ratio = (float)w / h;
            previewAspectFitter.aspectRatio = ratio;
        }

        cameraPreview.rectTransform.localEulerAngles =
            new Vector3(0, 0, -webCamTexture.videoRotationAngle);

        float scaleY = webCamTexture.videoVerticallyMirrored ? -1f : 1f;
        cameraPreview.rectTransform.localScale = new Vector3(1f, scaleY, 1f);
    }

    private void TryScanCenterArea()
    {
        try
        {
            int width = webCamTexture.width;
            int height = webCamTexture.height;

            Color32[] fullPixels = webCamTexture.GetPixels32();
            if (fullPixels == null || fullPixels.Length != width * height)
                return;

            int cropSize = Mathf.RoundToInt(Mathf.Min(width, height) * scanAreaPercent);
            int startX = (width - cropSize) / 2;
            int startY = (height - cropSize) / 2;

            Color32[] croppedPixels = CropPixels(fullPixels, width, startX, startY, cropSize, cropSize);
            Result result = barcodeReader.Decode(croppedPixels, cropSize, cropSize);

            if (result != null)
            {
                hasScanned = true;
                lastScannedText = result.Text;
                SetFrameColor(successColor);

                Debug.Log($"Code detected: {result.Text} ({result.BarcodeFormat})");

                bool validUrl = Uri.IsWellFormedUriString(lastScannedText, UriKind.Absolute);

                if (validUrl)
                {
                    UpdateStatus("QR code detected");
                }
                else
                {
                    UpdateStatus("Code detected, but not a valid URL");
                }

                if (confirmButton != null)
                    confirmButton.interactable = validUrl;

                if (openDirectButton != null)
                    openDirectButton.interactable = validUrl;

                if (rescanButton != null)
                    rescanButton.interactable = true;
            }
            else
            {
                // keep showing this during normal scanning
                UpdateStatus("No code detected yet");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Decode failed: " + e.Message);
            UpdateStatus("Decode failed. Try again.");
        }
    }

    private Color32[] CropPixels(Color32[] source, int sourceWidth, int startX, int startY, int cropWidth, int cropHeight)
    {
        Color32[] cropped = new Color32[cropWidth * cropHeight];

        for (int y = 0; y < cropHeight; y++)
        {
            int sourceRow = (startY + y) * sourceWidth;
            int destRow = y * cropWidth;

            for (int x = 0; x < cropWidth; x++)
                cropped[destRow + x] = source[sourceRow + startX + x];
        }

        return cropped;
    }

    private void SetFrameColor(Color color)
    {
        if (topLine != null) topLine.color = color;
        if (bottomLine != null) bottomLine.color = color;
        if (leftLine != null) leftLine.color = color;
        if (rightLine != null) rightLine.color = color;
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    private void UpdateResolutionText(string message)
    {
        if (textResolution != null)
            textResolution.text = "Camera Resolution: " + message;
    }

    private void ResetScanStateUIOnly()
    {
        hasScanned = false;
        lastScannedText = "";
        nextScanTime = 0f;

        UpdateStatus("No code detected yet");

        if (confirmButton != null)
            confirmButton.interactable = false;

        if (openDirectButton != null)
            openDirectButton.interactable = false;

        if (rescanButton != null)
            rescanButton.interactable = false;
    }

    public void OnRescanPressed()
    {
        Debug.Log("Rescan pressed");

        hasScanned = false;
        lastScannedText = "";
        nextScanTime = 0f;

        SetFrameColor(scanningColor);

        UpdateStatus("No code detected yet");

        if (confirmButton != null)
            confirmButton.interactable = false;

        if (openDirectButton != null)
            openDirectButton.interactable = false;

        if (rescanButton != null)
            rescanButton.interactable = false;
    }

    public void OnOpenDirectPressed()
    {
        if (string.IsNullOrEmpty(lastScannedText))
        {
            UpdateStatus("No code detected yet");
            return;
        }

        if (!Uri.IsWellFormedUriString(lastScannedText, UriKind.Absolute))
        {
            UpdateStatus("Code detected, but not a valid URL");
            return;
        }

        UpdateStatus("Opening URL in browser...");
        Debug.Log("Opening URL directly: " + lastScannedText);
        Application.OpenURL(lastScannedText);
    }

    public void OnConfirmPressed()
    {
        if (string.IsNullOrEmpty(lastScannedText))
        {
            UpdateStatus("No code detected yet");
            return;
        }

        if (!Uri.IsWellFormedUriString(lastScannedText, UriKind.Absolute))
        {
            UpdateStatus("Code detected, but not a valid URL");
            return;
        }

        Debug.Log("Saving URL: " + lastScannedText);
        ScanResultStore.SetUrl(lastScannedText);

        Debug.Log("Loading scene: " + homeSceneName);
        SceneManager.LoadScene(homeSceneName);
    }

    public void OnBackPressed()
    {
        SceneManager.LoadScene(homeSceneName);
    }

    private void OnDisable()
    {
        StopCamera();
    }

    private void OnDestroy()
    {
        StopCamera();
    }

    private void StopCamera()
    {
        cameraReady = false;

        if (webCamTexture != null)
        {
            if (webCamTexture.isPlaying)
                webCamTexture.Stop();

            webCamTexture = null;
        }
    }
}