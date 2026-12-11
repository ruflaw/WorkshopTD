using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TimeContainer : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseTimeScaleAction;

    [Header("References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button fastButton;
    [SerializeField] private Button slowButton;
    [SerializeField] private TextMeshProUGUI timeScaleLabel;

    [Header("Assets")]
    [SerializeField] private Sprite pausedImage;
    [SerializeField] private Sprite playingImage;

    private readonly float[] timeScales =
    {
        0.125f, 0.25f, 0.5f, 1f, 2f, 4f, 8f
    };

    private int timeScaleIndex = 3;
    private bool isPaused = false;

    private void Awake()
    {
        playButton.onClick.AddListener(OnTimePauseButtonPressed);
        fastButton.onClick.AddListener(OnTimeFastButtonPressed);
        slowButton.onClick.AddListener(OnTimeSlowButtonPressed);

        UpdateTimeScale();
    }

    private void Update()
    {
        if (pauseTimeScaleAction.action.WasPressedThisFrame())
        {
            OnTimePauseButtonPressed();
        }
    }

    private void OnDestroy()
    {
        playButton.onClick.RemoveListener(OnTimePauseButtonPressed);
        fastButton.onClick.RemoveListener(OnTimeFastButtonPressed);
        slowButton.onClick.RemoveListener(OnTimeSlowButtonPressed);
    }

    public void OnTimePauseButtonPressed()
    {
        isPaused = !isPaused;

        UpdateTimeScale();
    }

    public void OnTimeFastButtonPressed()
    {
        timeScaleIndex = Mathf.Min(timeScaleIndex + 1, timeScales.Length - 1);

        UpdateTimeScale();
    }

    public void OnTimeSlowButtonPressed()
    {
        timeScaleIndex = Mathf.Max(timeScaleIndex - 1, 0);

        UpdateTimeScale();
    }

    private void UpdateTimeScale()
    {
        Time.timeScale = isPaused ? 0f : timeScales[timeScaleIndex];

        timeScaleLabel.text = $"x{Time.timeScale:0.000}";

        playButton.image.sprite = isPaused ? pausedImage : playingImage;
    }
}
