using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField]
    private Button resumeButton;

    [SerializeField]
    private Button mainMenuButton;

    [SerializeField]
    private Button optionsButton;

    [SerializeField]
    private Button levelSelectButton; // новая кнопка

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            KitchenGameManager.Instance.TogglePauseGame();
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenuScene);
        });

        optionsButton.onClick.AddListener(() =>
        {
            OptionsUI.Instance.Show();
        });

        levelSelectButton.onClick.AddListener(() =>
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f; // снимаем паузу
            // Загружаем сцену выбора уровней
            SceneManager.LoadScene("LevelSelectScene");
        });
    }

    private void Start()
    {
        KitchenGameManager.Instance.OnGamePaused += OnPaused;
        KitchenGameManager.Instance.OnGameUnPaused += OnUnPaused;
        Hide();
    }

    private void OnPaused(object sender, EventArgs e)
    {
        Show();
        if (FPSPlayerInteraction.Instance != null)
            FPSPlayerInteraction.Instance.UnlockCursor();
        else
            Cursor.lockState = CursorLockMode.None;
    }

    private void OnUnPaused(object sender, EventArgs e)
    {
        Hide();
        if (FPSPlayerInteraction.Instance != null)
            FPSPlayerInteraction.Instance.LockCursor();
        else
            Cursor.lockState = CursorLockMode.Locked;
    }

    private void Show() => gameObject.SetActive(true);

    private void Hide() => gameObject.SetActive(false);
}
