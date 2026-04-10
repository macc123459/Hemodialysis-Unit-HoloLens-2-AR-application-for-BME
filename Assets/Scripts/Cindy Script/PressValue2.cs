using UnityEngine;
using TMPro;

public class PressValue2 : MonoBehaviour
{
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private int currentValue = 0;
    [SerializeField] private int increaseStep = 20;
    [SerializeField] private int maxValue = 300;

    private void Start()
    {
        UpdateText();
    }

    public void IncreaseValue()
    {
        currentValue += increaseStep;

        if (currentValue > maxValue)
            currentValue = maxValue;

        UpdateText();
    }

    private void UpdateText()
    {
        if (valueText != null)
            valueText.text = currentValue.ToString();
    }
}