using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class Settings : MonoBehaviour
{
    [SerializeField] private Slider robberyTimeSlider;
    [SerializeField] private TextMeshProUGUI robberyTimeText;

    [SerializeField] private Slider volumeSlider;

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

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.wholeNumbers = false;
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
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

    public void SetVolume(float value)
    { 
        AudioListener.volume = value;
    }
}