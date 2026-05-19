using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    public static LevelSelectUI Instance { get; private set; }

    [SerializeField]
    private Slider timeSlider;

    [SerializeField]
    private TextMeshProUGUI timeValueText;

    [SerializeField]
    private Toggle trainingModeToggle;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (timeSlider != null)
        {
            timeSlider.minValue = 10;
            timeSlider.maxValue = 600;
            timeSlider.wholeNumbers = true;
            timeSlider.value = 180;
            timeSlider.onValueChanged.AddListener(OnTimeSliderChanged);
        }
        if (trainingModeToggle != null)
        {
            trainingModeToggle.onValueChanged.AddListener(OnTrainingModeToggled);
        }
        OnTimeSliderChanged(timeSlider != null ? timeSlider.value : 180);
    }

    private void OnTimeSliderChanged(float value)
    {
        if (timeValueText != null)
        {
            int minutes = Mathf.FloorToInt(value / 60);
            int seconds = Mathf.FloorToInt(value % 60);
            timeValueText.text = $"{minutes:0}:{seconds:00}";
        }
        if (trainingModeToggle != null && trainingModeToggle.isOn && timeSlider != null)
            timeSlider.interactable = false;
        else if (timeSlider != null)
            timeSlider.interactable = true;
    }

    private void OnTrainingModeToggled(bool isOn)
    {
        if (timeSlider != null)
            timeSlider.interactable = !isOn;
    }

    public void LoadLevelWithSettings(LevelConfigSO config, string sceneName)
    {
        SelectedLevel.LevelConfigSO = config;
        SelectedLevel.IsTrainingMode = trainingModeToggle != null && trainingModeToggle.isOn;
        if (SelectedLevel.IsTrainingMode)
            SelectedLevel.CustomTimeLimit = 0f;
        else
            SelectedLevel.CustomTimeLimit = timeSlider != null ? timeSlider.value : 0f;
        SceneManager.LoadScene(sceneName);
    }
}
