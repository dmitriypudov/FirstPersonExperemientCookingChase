using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameWinUI : MonoBehaviour
{
    [SerializeField]
    private Button nextLevelButton;

    [SerializeField]
    private Button restartButton; // новая кнопка

    [SerializeField]
    private string levelSelectSceneName = "LevelSelectScene";

    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;
        Hide();

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);
    }

    private void KitchenGameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameWin())
        {
            Show();
            UpdateNextLevelButton();
        }
        else
        {
            Hide();
        }
    }

    private void UpdateNextLevelButton()
    {
        LevelConfigSO current = KitchenGameManager.Instance.GetLevelConfigSO();
        int nextLevelNumber = current.levelNumber + 1;
        bool hasNextAndUnlocked = LevelProgressManager.IsLevelUnlocked(nextLevelNumber);
        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(hasNextAndUnlocked);
    }

    public void NextLevel()
    {
        LevelConfigSO current = KitchenGameManager.Instance.GetLevelConfigSO();
        int nextLevelNumber = current.levelNumber + 1;
        if (!LevelProgressManager.IsLevelUnlocked(nextLevelNumber))
        {
            Debug.LogWarning("Следующий уровень ещё не разблокирован!");
            return;
        }
        LevelConfigSO nextConfig = GetLevelConfigByNumber(nextLevelNumber);
        if (nextConfig == null)
            return;
        Time.timeScale = 1f;
        SelectedLevel.LevelConfigSO = nextConfig;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RestartLevel()
    {
        KitchenGameManager.Instance.RestartLevel();
    }

    private LevelConfigSO GetLevelConfigByNumber(int levelNumber)
    {
        string path = $"LevelConfigs/Level_{levelNumber}_Config";
        LevelConfigSO config = Resources.Load<LevelConfigSO>(path);
        if (config == null)
            Debug.LogError($"Не найден конфиг для уровня {levelNumber} в Resources по пути {path}");
        return config;
    }

    public void BackToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectSceneName);
    }

    private void Show()
    {
        gameObject.SetActive(true);
        if (FPSPlayerInteraction.Instance != null)
            FPSPlayerInteraction.Instance.UnlockCursor();
        else if (Player.Instance != null)
            Cursor.lockState = CursorLockMode.None;
    }

    private void Hide()
    {
        gameObject.SetActive(false);
        if (FPSPlayerInteraction.Instance != null)
            FPSPlayerInteraction.Instance.LockCursor();
        else if (Player.Instance != null)
            Cursor.lockState = CursorLockMode.Locked;
    }
}
