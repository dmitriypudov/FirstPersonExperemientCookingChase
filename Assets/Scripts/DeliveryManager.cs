using System;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;

    public static DeliveryManager Instance { get; private set; }

    [SerializeField]
    private RecipeListSO recipeListSO;

    [Header("Boost Spawn")]
    [SerializeField]
    private GameObject boostPrefab;
    private Transform[] boostSpawnPoints;
    private bool boostSpawned = false;

    private LevelConfigSO levelConfigSO;
    private List<RecipeSO> waitingRecipeSOList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipesMax = 4;
    private int successfulRecipesAmount;

    private void Awake()
    {
        Instance = this;
        waitingRecipeSOList = new List<RecipeSO>();
    }

    private void Start()
    {
        if (KitchenGameManager.Instance != null)
        {
            levelConfigSO = KitchenGameManager.Instance.GetLevelConfigSO();
            if (levelConfigSO != null)
            {
                spawnRecipeTimerMax = levelConfigSO.spawnRecipeTimerMax;
                waitingRecipesMax = levelConfigSO.waitingRecipesMax;
                Debug.Log("DeliveryManager level: " + levelConfigSO.levelName);
                Debug.Log("Recipes count: " + levelConfigSO.availableRecipeSOList.Count);
            }
        }
        else
        {
            Debug.LogWarning(
                "KitchenGameManager не найден, работаем без уровней (спавн рецептов отключён)."
            );
        }
        FindBoostSpawnPoints();
    }

    private void Update()
    {
        if (KitchenGameManager.Instance == null || !KitchenGameManager.Instance.IsGamePlaying())
            return;

        spawnRecipeTimer -= Time.deltaTime;
        if (spawnRecipeTimer <= 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if (
                waitingRecipeSOList.Count < waitingRecipesMax
                && levelConfigSO != null
                && levelConfigSO.availableRecipeSOList.Count > 0
            )
            {
                RecipeSO waitingRecipeSO = levelConfigSO.availableRecipeSOList[
                    UnityEngine.Random.Range(0, levelConfigSO.availableRecipeSOList.Count)
                ];
                Debug.Log("New order: " + waitingRecipeSO.recipeName);
                waitingRecipeSOList.Add(waitingRecipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];
            if (
                waitingRecipeSO.kitchenObjectSOList.Count
                == plateKitchenObject.GetKitchenObjectsSOList().Count
            )
            {
                bool allIngredientsMatch = true;
                foreach (KitchenObjectSO recipeItem in waitingRecipeSO.kitchenObjectSOList)
                {
                    bool found = false;
                    foreach (
                        KitchenObjectSO plateItem in plateKitchenObject.GetKitchenObjectsSOList()
                    )
                    {
                        if (plateItem == recipeItem)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        allIngredientsMatch = false;
                        break;
                    }
                }

                if (allIngredientsMatch)
                {
                    successfulRecipesAmount++;

                    // Спавн бустера только не в тренировочном режиме
                    if (
                        !SelectedLevel.IsTrainingMode
                        && successfulRecipesAmount == 2
                        && !boostSpawned
                    )
                        SpawnBoost();

                    // Проверка победы только не в тренировочном режиме
                    if (
                        !SelectedLevel.IsTrainingMode
                        && KitchenGameManager.Instance != null
                        && levelConfigSO != null
                        && successfulRecipesAmount >= levelConfigSO.successfulRecipesToWin
                    )
                    {
                        KitchenGameManager.Instance.SetGameWin();
                        LevelProgressManager.UnlockNextLevel(levelConfigSO.levelNumber);
                    }

                    waitingRecipeSOList.RemoveAt(i);
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
    }

    private void FindBoostSpawnPoints()
    {
        GameObject spawnPointsContainer = GameObject.Find("BoostSpawnPoints");
        if (spawnPointsContainer != null)
        {
            List<Transform> points = new List<Transform>();
            foreach (Transform child in spawnPointsContainer.transform)
                points.Add(child);
            boostSpawnPoints = points.ToArray();
            Debug.Log($"Found boost spawn points: {boostSpawnPoints.Length}");
        }
        else
        {
            Debug.LogWarning("BoostSpawnPoints not found in this scene.");
            boostSpawnPoints = new Transform[0];
        }
    }

    private void SpawnBoost()
    {
        if (boostSpawned)
            return;
        if (boostSpawnPoints == null || boostSpawnPoints.Length == 0)
        {
            FindBoostSpawnPoints();
            if (boostSpawnPoints == null || boostSpawnPoints.Length == 0)
            {
                Debug.LogWarning("No spawn points for boost");
                return;
            }
        }
        if (boostPrefab == null)
        {
            Debug.LogWarning("BoostPrefab not assigned");
            return;
        }

        Transform spawnPoint = boostSpawnPoints[
            UnityEngine.Random.Range(0, boostSpawnPoints.Length)
        ];
        Instantiate(boostPrefab, spawnPoint.position, Quaternion.identity);
        boostSpawned = true;
        Debug.Log("Boost spawned at " + spawnPoint.name);
    }

    public List<RecipeSO> GetWaitingRecipeSOList() => waitingRecipeSOList;

    public int GetSuccessfulRecipesAmount() => successfulRecipesAmount;
}
