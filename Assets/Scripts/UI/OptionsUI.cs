using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    public static OptionsUI Instance { get; private set; }

    [SerializeField]
    private Button soundEffectsButton;

    [SerializeField]
    private Button musicButton;

    [SerializeField]
    private Button closeButton;

    [SerializeField]
    private TextMeshProUGUI soundEffectsText;

    [SerializeField]
    private TextMeshProUGUI musicText;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one OptionsUI instance");
            return;
        }
        Instance = this;

        if (soundEffectsButton != null)
            soundEffectsButton.onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null)
                    SoundManager.Instance.ChangeVolume();
                UpdateVisual();
            });

        if (musicButton != null)
            musicButton.onClick.AddListener(() =>
            {
                if (MusicManager.Instance != null)
                    MusicManager.Instance.ChangeVolume();
                UpdateVisual();
            });

        if (closeButton != null)
            closeButton.onClick.AddListener(Hide);
    }

    private void Start()
    {
        if (KitchenGameManager.Instance != null)
            KitchenGameManager.Instance.OnGameUnPaused += KitchenGameManager_OnGameUnpaused;

        UpdateVisual();
        Hide();
    }

    private void KitchenGameManager_OnGameUnpaused(object sender, EventArgs e)
    {
        Hide();
    }

    private void UpdateVisual()
    {
        if (soundEffectsText != null)
        {
            float volume = (SoundManager.Instance != null) ? SoundManager.Instance.GetVolume() : 1f;
            soundEffectsText.text = "Sound Effects: " + Mathf.Round(volume * 10f);
        }
        if (musicText != null)
        {
            float volume = (MusicManager.Instance != null) ? MusicManager.Instance.GetVolume() : 1f;
            musicText.text = "Music: " + Mathf.Round(volume * 10f);
        }
    }

    public void Show() => gameObject.SetActive(true);

    private void Hide() => gameObject.SetActive(false);
}
