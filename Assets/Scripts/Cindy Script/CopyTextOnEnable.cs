using UnityEngine;
using TMPro;
using System.Globalization;
using System.Text.RegularExpressions;

public class CalculateTextDifferenceOnEnable : MonoBehaviour
{
    [Header("Input texts")]
    [SerializeField] private TMP_Text text1;
    [SerializeField] private TMP_Text text2;

    [Header("Output text")]
    [SerializeField] private TMP_Text resultText;

    [Header("Display")]
    [SerializeField] private string unit = " mmHg";
    [SerializeField] private bool roundToInt = true;

    private void OnEnable()
    {
        CalculateNow();
    }

    public void CalculateNow()
    {
        if (text1 == null || text2 == null || resultText == null)
            return;

        float value1 = ExtractNumber(text1.text);
        float value2 = ExtractNumber(text2.text);

        float result = value2 - value1;

        if (roundToInt)
            resultText.text = Mathf.RoundToInt(result).ToString() + unit;
        else
            resultText.text = result.ToString("0.##", CultureInfo.InvariantCulture) + unit;
    }

    private float ExtractNumber(string input)
    {
        if (string.IsNullOrEmpty(input))
            return 0f;

        Match match = Regex.Match(input, @"-?\d+(\.\d+)?");
        if (match.Success)
        {
            if (float.TryParse(match.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                return value;
        }

        return 0f;
    }
}