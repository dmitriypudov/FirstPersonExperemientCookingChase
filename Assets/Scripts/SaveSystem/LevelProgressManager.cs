using UnityEngine;

public static class LevelProgressManager
{
    private const string MAX_UNLOCKED_LEVEL_KEY = "MaxUnlockedLevel";
    private const int START_LEVEL = 1;

    // Какой максимальный уровень открыт
    public static int GetMaxUnlockedLevel()
    {
        // Если никогда не сохраняли, открыт только 1 уровень
        if (!PlayerPrefs.HasKey(MAX_UNLOCKED_LEVEL_KEY))
            return START_LEVEL;
        return PlayerPrefs.GetInt(MAX_UNLOCKED_LEVEL_KEY);
    }

    // Вызвать после победы на уровне levelNumber
    public static void UnlockNextLevel(int completedLevelNumber)
    {
        int nextLevel = completedLevelNumber + 1;
        int currentMax = GetMaxUnlockedLevel();
        if (nextLevel > currentMax)
        {
            PlayerPrefs.SetInt(MAX_UNLOCKED_LEVEL_KEY, nextLevel);
            PlayerPrefs.Save(); // сразу сохраняем
            Debug.Log($"Уровень {nextLevel} разблокирован!");
        }
    }

    // Можно ли играть на уровне levelNumber
    public static bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetMaxUnlockedLevel();
    }
}
