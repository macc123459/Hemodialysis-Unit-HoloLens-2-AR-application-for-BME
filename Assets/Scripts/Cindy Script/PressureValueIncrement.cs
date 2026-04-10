using UnityEngine;
using TMPro;

public class PressureValueIncrement : MonoBehaviour
{
    [Header("Text to update")]
    [SerializeField] private TMP_Text valueText;

    [Header("Value settings")]
    [SerializeField] private int currentValue = 0;
    [SerializeField] private int increaseStep = 20;
    [SerializeField] private int maxValue = 300;
    [SerializeField] private string unit = " mmHg";

    private void Start()
    {
        UpdateText();
    }

    public void IncreaseValue()
    {
        int randomOffset = Random.Range(-1, 2); // -1, 0, 1
        currentValue += increaseStep + randomOffset;

        if (currentValue > maxValue)
            currentValue = maxValue;

        UpdateText();
    }

    private void UpdateText()
    {
        if (valueText != null)
        {
            valueText.text = currentValue.ToString() + unit;
        }
    }
}