/*
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ZXing;
using ZXing.Common;

public class ScanSceneUI : MonoBehaviour
{
    [Header("UI References")]
    public RawImage cameraPreview;          // Assign Canvas/CameraPreview
    public RectTransform scanBoxRect;       // Assign Canvas/ScanBox
    public Text resultText;                 // Assign CentralDoc (must be a UI Text)

    [Header("Scan Settings")]
    public float scanInterval = 0.3f;       // seconds between scan attempts
    [Range(0.2f, 0.8f)]
    public float scanAreaPercent = 0.5f;    // center crop area as % of min(width,height)
    public float scanBoxSize = 450f;        // UI square box size
    public bool autoOpenURL = false;        // keep false for now

    [Header("Scan Frame")]
    public Image topLine;
    public Image bottomLine;
    public Image leftLine;
    public Image rightLine;

    public Color scanningColor = Color.white;
    public Color successColor = Color.green;

    private WebCamTexture webCamTexture;
    private IBarcodeReader barcodeReader;
    private float nextScanTime;
    private bool hasScanned = false;
    private string lastScannedText = "";

    private void SetFrameColor(Color color)
    {
        if (topLine != null) topLine.color = color;
        if (bottomLine != null) bottomLine.color = color;
        if (leftLine != null) leftLine.color = color;
        if (rightLine != null) rightLine.color = color;
    }

    private void Start()
    {
        // 1. Create barcode reader
        barcodeReader = new BarcodeReader
        {
            AutoRotate = true,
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

        // 2. Keep scan box centered and square
        if (scanBoxRect != null)
        {
            scanBoxRect.anchorMin = new Vector2(0.5f, 0.5f);
            scanBoxRect.anchorMax = new Vector2(0.5f, 0.5f);
            scanBoxRect.pivot = new Vector2(0.5f, 0.5f);
            scanBoxRect.anchoredPosition = Vector2.zero;
            scanBoxRect.sizeDelta = new Vector2(scanBoxSize, scanBoxSize);
        }

        // 3. Init result text
        if (resultText != null)
        {
            resultText.text = "Scanning...";
        }

        // 4. Start camera
        webCamTexture = new WebCamTexture();

        if (cameraPreview != null)
        {
            cameraPreview.texture = webCamTexture;
            if (cameraPreview.material != null)
            {
                cameraPreview.material.mainTexture = webCamTexture;
            }
        }

        webCamTexture.Play();

        SetFrameColor(scanningColor);
    }

    private void Update()
    {
        if (hasScanned)
            return;

        if (webCamTexture == null || !webCamTexture.isPlaying)
            return;

        if (Time.time < nextScanTime)
            return;

        // camera not ready yet
        if (webCamTexture.width <= 32 || webCamTexture.height <= 32)
            return;

        nextScanTime = Time.time + scanInterval;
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
                return;

            // Center square crop
            int cropSize = Mathf.RoundToInt(Mathf.Min(width, height) * scanAreaPercent);
            int startX = (width - cropSize) / 2;
            int startY = (height - cropSize) / 2;

            Color32[] croppedPixels = CropPixels(
                fullPixels,
                width,
                startX,
                startY,
                cropSize,
                cropSize
            );

            Result result = barcodeReader.Decode(croppedPixels, cropSize, cropSize);

            if (result != null)
            {
                hasScanned = true;
                lastScannedText = result.Text;
                SetFrameColor(successColor);

                Debug.Log($"Code detected: {result.Text} ({result.BarcodeFormat})");

                if (resultText != null)
                {
                    resultText.text = $"Detected:\n{result.Text}\nType: {result.BarcodeFormat}";
                }

                HandleResult(result);
            }
            else
            {
                if (resultText != null)
                {
                    resultText.text = "Scanning...";
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Decode failed: " + e.Message);
        }
    }

    private Color32[] CropPixels(
        Color32[] source,
        int sourceWidth,
        int startX,
        int startY,
        int cropWidth,
        int cropHeight)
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

    private void HandleResult(Result result)
    {
        string text = result.Text;

        // For now, do NOT auto open by default
        if (autoOpenURL && Uri.IsWellFormedUriString(text, UriKind.Absolute))
        {
            Debug.Log("Opening URL: " + text);
            Application.OpenURL(text);
        }
        else
        {
            Debug.Log("Decoded: " + text);
        }
    }

    // Optional: call this from a button later if you want to scan again
    public void ResetScanner()
    {
        hasScanned = false;
        lastScannedText = "";
        nextScanTime = 0f;
        SetFrameColor(scanningColor);

        if (resultText != null)
        {
            resultText.text = "Scanning...";
        }
    }

    public string GetLastScannedText()
    {
        return lastScannedText;
    }

    private void OnDestroy()
    {
        if (webCamTexture != null)
        {
            if (webCamTexture.isPlaying)
                webCamTexture.Stop();

            webCamTexture = null;
        }
    }
}
*/