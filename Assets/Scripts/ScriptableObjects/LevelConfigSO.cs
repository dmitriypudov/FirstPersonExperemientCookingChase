using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfigSO", menuName = "Scriptable Objects/LevelConfigSO")]
public class LevelConfigSO : ScriptableObject
{
    [Header("Level Info")]
    public string levelName;
    public int levelNumber;

    [Header("Game Timer")]
    public float gamePlayingTimerMax = 120f;

    [Header("Orders")]
    public float spawnRecipeTimerMax = 6f;
    public int waitingRecipesMax = 1;
    public int successfulRecipesToWin = 3;

    [Header("Recipes")]
    public List<RecipeSO> availableRecipeSOList;

    [Header("Next Level")]
    public LevelConfigSO nextLevelConfigSO;

    [Header("Level Visuals")]
    public GameObject kitchenPrefab;
}
