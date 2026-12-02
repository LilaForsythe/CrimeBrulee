using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider robberyTimeSlider;
    [SerializeField] private TextMeshProUGUI robberyTimeText;

    private const int MinRobberyTime = 10;
    private const int MaxRobberyTime = 30;

    void Start()
    {
        robberyTimeSlider.minValue = MinRobberyTime;
        robberyTimeSlider.maxValue = MaxRobberyTime;
        robberyTimeSlider.wholeNumbers = true;

        //show the current setting (12 by default)
        robberyTimeSlider.value = GlobalVariables.shoppingTime;
        UpdateText();

        robberyTimeSlider.onValueChanged.AddListener(SetRobberyTime);
    }

    public void SetRobberyTime(float value)
    {
        GlobalVariables.shoppingTime = (int)value;
        UpdateText();
    }

    void UpdateText()
    {
        if (robberyTimeText != null)
        {
            robberyTimeText.text = "Robbery Time: " + GlobalVariables.shoppingTime + "s";
        }
    }
}