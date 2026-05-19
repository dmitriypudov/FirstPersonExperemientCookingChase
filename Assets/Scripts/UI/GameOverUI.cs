using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI recipesDeliveriedText;

    [SerializeField]
    private Button restartButton;

    [SerializeField]
    private Button mainMenuButton;

    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += OnStateChanged;
        Hide();

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(BackToMainMenu);
    }

    private void Update()
    {
        // Принудительно поддерживаем курсор разблокированным, пока окно активно
        if (gameObject.activeInHierarchy)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void OnStateChanged(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameOver())
        {
            Show();
            StartCoroutine(UpdateTextAfterDelay());
        }
        else
        {
            Hide();
        }
    }

    private IEnumerator UpdateTextAfterDelay()
    {
        yield return null;
        if (recipesDeliveriedText != null && DeliveryManager.Instance != null)
            recipesDeliveriedText.text = DeliveryManager
                .Instance.GetSuccessfulRecipesAmount()
                .ToString();
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;
        KitchenGameManager.Instance.RestartLevel();
    }

    private void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    private void Show() => gameObject.SetActive(true);

    private void Hide() => gameObject.SetActive(false);
}
