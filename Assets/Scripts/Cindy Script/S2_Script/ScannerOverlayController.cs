using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ZXing;
using ZXing.Common;

public class ScannerOverlayController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private RawImage cameraPreview;
    [SerializeField] private RectTransform scanBoxRect;
    [SerializeField] private TMP_Text urlText;
    [SerializeField] private Button openUrlButton;
    [SerializeField] private Button rescanButton;
    [SerializeField] private Button closeButton;

    [Header("Scan Frame")]
    [SerializeField] private Image topLine;
    [SerializeField] private Image bottomLine;
    [SerializeField] private Image leftLine;
    [SerializeField] private Image rightLine;

    [Header("Scan Settings")]
    [SerializeField] private float scanInterval = 0.3f;
    [SerializeField, Range(0.2f, 0.9f)] private float scanAreaPercent = 0.6f;
    [SerializeField] private float scanBoxSize = 380f;

    [Header("Colors")]
    [SerializeField] private Color scanningColor = new Color(0.95f, 0.83f, 0.29f, 1f);
    [SerializeField] private Color successColor = new Color(0.22f, 0.85f, 0.54f, 1f);

    private WebCamTexture webCamTexture;
    private IBarcodeReader barcodeReader;
    private float nextScanTime;
    private bool hasScanned;
    private bool cameraReady;
    private string lastScannedText = "";

    private void Awake()
    {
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

        if (scanBoxRect != null)
        {
            scanBoxRect.sizeDelta = new Vector2(scanBoxSize, scanBoxSize);
        }

        ResetUiState();
    }

    private void OnEnable()
    {
        Debug.Log("ScannerOverlayController OnEnable()");
        ResetUiState();
        StartCoroutine(StartCameraRoutine());
    }

    private void OnDisable()
    {
        StopCamera();
    }

    private IEnumerator StartCameraRoutine()
    {
        Debug.Log("StartCameraRoutine() started");
        yield return null;
        yield return new WaitForSeconds(0.2f);

        Debug.Log("StartCameraRoutine() about to call StartCamera()");
        StartCamera();

        if (webCamTexture == null)
            yield break;

        float timeout = 10f;
        float timer = 0f;

        while (timer < timeout)
        {
            if (webCamTexture.didUpdateThisFrame && webCamTexture.width > 32 && webCamTexture.height > 32)
            {
                cameraReady = true;
                Debug.Log("Camera ready: " + webCamTexture.width + " x " + webCamTexture.height);

                if (urlText != null)
                    urlText.text = "Align QR inside yellow box";

                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        Debug.LogWarning("Camera started but no valid frame arrived.");
        if (urlText != null)
            urlText.text = "Camera opened, but no frame received.";
    }

    private void StartCamera()
    {
        Debug.Log("StartCamera() called");

        StopCamera();

        if (cameraPreview == null)
        {
            Debug.LogWarning("cameraPreview is NULL");
            if (urlText != null)
                urlText.text = "Camera preview not assigned.";
            return;
        }

        if (WebCamTexture.devices == null || WebCamTexture.devices.Length == 0)
        {
            Debug.LogWarning("No webcam devices found.");
            if (urlText != null)
                urlText.text = "No camera found.";
            return;
        }

        for (int i = 0; i < WebCamTexture.devices.Length; i++)
        {
            Debug.Log("Found camera [" + i + "] = " + WebCamTexture.devices[i].name);
        }

        string deviceName = WebCamTexture.devices[0].name;
        Debug.Log("Using camera = " + deviceName);

        webCamTexture = new WebCamTexture(deviceName);

        cameraPreview.texture = webCamTexture;
        cameraPreview.color = Color.white;

        webCamTexture.Play();
        Debug.Log("webCamTexture.Play() called");
    }

    private void Update()
    {
        if (!cameraReady || webCamTexture == null || !webCamTexture.isPlaying)
            return;

        if (hasScanned)
            return;

        if (Time.time < nextScanTime)
            return;

        if (webCamTexture.width <= 32 || webCamTexture.height <= 32)
            return;

        nextScanTime = Time.time + scanInterval;

        Debug.Log("Trying scan... width=" + webCamTexture.width + " height=" + webCamTexture.height);

        TryScanCenterArea();
    }

    private void TryScanCenterArea()
    {
        try
        {
            int width = webCamTexture.width;
            int height = webCamTexture.height;

            Color32[] fullPixels = webCamTexture.GetPixels32();
            if (fullPixels == null || fullPixels.Length != width * height)
            {
                Debug.Log("Scan skipped: pixels invalid");
                return;
            }

            int cropSize = Mathf.RoundToInt(Mathf.Min(width, height) * scanAreaPercent);
            int startX = (width - cropSize) / 2;
            int startY = (height - cropSize) / 2;

            Debug.Log("CropSize=" + cropSize + " startX=" + startX + " startY=" + startY);

            Color32[] croppedPixels = CropPixels(fullPixels, width, startX, startY, cropSize, cropSize);
            Result result = barcodeReader.Decode(croppedPixels, cropSize, cropSize);

            if (result == null)
            {
                Debug.Log("No QR detected this scan.");
                return;
            }

            lastScannedText = result.Text;
            hasScanned = true;
            SetFrameColor(successColor);

            Debug.Log("QR detected: " + lastScannedText);

            bool validUrl = Uri.IsWellFormedUriString(lastScannedText, UriKind.Absolute);

            if (urlText != null)
            {
                if (validUrl)
                    urlText.text = "QR detected\n" + lastScannedText;
                else
                    urlText.text = "Scanned content is not a URL\n" + lastScannedText;
            }

            if (openUrlButton != null)
                openUrlButton.interactable = validUrl;

            if (rescanButton != null)
                rescanButton.interactable = true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("Decode failed: " + e.Message);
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
            {
                cropped[destRow + x] = source[sourceRow + startX + x];
            }
        }

        return cropped;
    }

    private void ResetUiState()
    {
        hasScanned = false;
        cameraReady = false;
        lastScannedText = "";
        nextScanTime = 0f;

        if (urlText != null)
            urlText.text = "Starting camera...";

        if (openUrlButton != null)
            openUrlButton.interactable = false;

        if (rescanButton != null)
            rescanButton.interactable = false;

        SetFrameColor(scanningColor);
    }

    private void SetFrameColor(Color color)
    {
        if (topLine != null) topLine.color = color;
        if (bottomLine != null) bottomLine.color = color;
        if (leftLine != null) leftLine.color = color;
        if (rightLine != null) rightLine.color = color;
    }

    public void OpenScannedUrlAndClose()
    {
        if (string.IsNullOrEmpty(lastScannedText))
            return;

        if (!Uri.IsWellFormedUriString(lastScannedText, UriKind.Absolute))
            return;

        Application.OpenURL(lastScannedText);
        CloseOverlay();
    }

    public void Rescan()
    {
        hasScanned = false;
        lastScannedText = "";
        nextScanTime = 0f;

        cameraReady = (webCamTexture != null && webCamTexture.isPlaying);

        if (urlText != null)
            urlText.text = "Align QR inside yellow box";

        if (openUrlButton != null)
            openUrlButton.interactable = false;

        if(rescanButton != null)
            rescanButton.interactable = false;

        SetFrameColor(scanningColor);

        if (webCamTexture == null || webCamTexture.isPlaying)
        {
            StopAllCoroutines();
            StartCoroutine(StartCameraRoutine());
        }
    }

    public void CloseOverlay()
    {
        gameObject.SetActive(false);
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