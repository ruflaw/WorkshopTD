using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Menu))]
public class OptionsMenu : MonoBehaviour
{
    [Header("Mouse Sensitivity")]
    [SerializeField] private Slider mouseSensSlider;
    [SerializeField] private TextMeshProUGUI mouseSensValueLabel;

    private void Start()
    {
        OnMouseSensSliderValueChanged(PlayerSettings.mouseSens);
        mouseSensSlider.value = PlayerSettings.mouseSens;
    }

    // Events Callback
    public void OnMouseSensSliderValueChanged(float value)
    {
        PlayerSettings.mouseSens = value;
        mouseSensValueLabel.text = PlayerSettings.mouseSens.ToString("0.00");
    }
}
