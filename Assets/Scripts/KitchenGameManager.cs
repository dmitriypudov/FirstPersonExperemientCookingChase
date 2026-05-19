using System;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour
{
    public static KitchenGameManager Instance { get; private set; }

    public event EventHandler OnStateChanged;
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnPaused;

    private enum State
    {
        WaitingToStart,
        CountDownToStart,
        GamePlaying,
        GameOver,
        GameWin,
    }

    private State state;
    private float waitingToStartTimer = 1f;
    private float countdownToStartTimer = 3f;
    private float gamePlayingTimer;

    [SerializeField]
    private LevelConfigSO levelConfigSO;

    private float gamePlayingTimerMax;
    private bool isGamePaused = false;

    private void Awake()
    {
        Instance = this;

        if (SelectedLevel.LevelConfigSO != null)
        {
            levelConfigSO = SelectedLevel.LevelConfigSO;
        }

        state = State.WaitingToStart;
    }

    private void Start()
    {
        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;
        if (SelectedLevel.IsTrainingMode)
        {
            // Тренировка: длительность бесконечная (например, 9999 минут)
            gamePlayingTimerMax = 9999f;
            // Можно также отключить проверку победы, но оставим как есть,
            // т.к. уровень никогда не закончится по таймеру
        }
        else if (SelectedLevel.CustomTimeLimit > 0)
        {
            gamePlayingTimerMax = SelectedLevel.CustomTimeLimit;
        }
        else
        {
            gamePlayingTimerMax = levelConfigSO.gamePlayingTimerMax;
        }

        Debug.Log("Loaded level: " + levelConfigSO.levelName);
        Debug.Log("Level timer: " + levelConfigSO.gamePlayingTimerMax);
        Debug.Log("Recipes to win: " + levelConfigSO.successfulRecipesToWin);
        Debug.Log("Available recipes count: " + levelConfigSO.availableRecipeSOList.Count);
    }

    public LevelConfigSO GetLevelConfigSO()
    {
        return levelConfigSO;
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        TogglePauseGame();
    }

    private void Update()
    {
        switch (state)
        {
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                if (waitingToStartTimer < 0f)
                {
                    state = State.CountDownToStart;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;

            case State.CountDownToStart:
                countdownToStartTimer -= Time.deltaTime;
                if (countdownToStartTimer < 0f)
                {
                    state = State.GamePlaying;

                    // Если тренировочный режим – ставим большое число, чтобы таймер не кончился
                    if (SelectedLevel.IsTrainingMode)
                        gamePlayingTimer = 999999f;
                    else
                        gamePlayingTimer = gamePlayingTimerMax;

                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;

            case State.GamePlaying:
                // Уменьшаем таймер только если НЕ тренировка
                if (!SelectedLevel.IsTrainingMode)
                {
                    gamePlayingTimer -= Time.deltaTime;
                    if (gamePlayingTimer < 0f)
                    {
                        state = State.GameOver;
                        OnStateChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                break;

            case State.GameOver:
                break;
            case State.GameWin:
                break;
        }
        Debug.Log(state);
    }

    public void SetGameWin()
    {
        state = State.GameWin;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsGameWin()
    {
        return state == State.GameWin;
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public bool IsCountdownToStartActive()
    {
        return state == State.CountDownToStart;
    }

    public float GetCountdownToStartTimer()
    {
        return countdownToStartTimer;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public float GetGamePlayingTimerNormalized()
    {
        return 1 - (gamePlayingTimer / gamePlayingTimerMax);
    }

    public void TogglePauseGame()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused)
        {
            Time.timeScale = 0f;
            OnGamePaused?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1f;
            OnGameUnPaused?.Invoke(this, EventArgs.Empty);
        }
    }

    public void RestartLevel()
{
    // Сбрасываем паузу, если она была
    Time.timeScale = 1f;
    // Перезагружаем текущую сцену
    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
    );
}
}
