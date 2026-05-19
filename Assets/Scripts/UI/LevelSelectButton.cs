using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField]
    private LevelConfigSO levelConfigSO;

    [SerializeField]
    private string gameSceneName = "GameScene";

    private Button button;
    private int levelNumber;

    void Start()
    {
        button = GetComponent<Button>();
        if (levelConfigSO != null)
            levelNumber = levelConfigSO.levelNumber;

        // Проверяем, открыт ли уровень
        if (!LevelProgressManager.IsLevelUnlocked(levelNumber))
        {
            if (button != null)
                button.interactable = false;
            var text = GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (text != null)
                text.color = Color.gray;
        }
        else
        {
            if (button != null)
                button.interactable = true;
        }
    }

    public void SelectLevel()
    {
        if (!LevelProgressManager.IsLevelUnlocked(levelNumber))
        {
            Debug.LogWarning($"Уровень {levelNumber} заблокирован!");
            return;
        }

        // Если на сцене есть LevelSelectUI (синглтон), используем его настройки времени/тренировки
        if (LevelSelectUI.Instance != null)
        {
            LevelSelectUI.Instance.LoadLevelWithSettings(levelConfigSO, gameSceneName);
        }
        else
        {
            // Старый способ (на случай, если LevelSelectUI отсутствует)
            SelectedLevel.LevelConfigSO = levelConfigSO;
            SelectedLevel.IsTrainingMode = false;
            SelectedLevel.CustomTimeLimit = 0f;
            SceneManager.LoadScene(gameSceneName);
        }
    }
}
