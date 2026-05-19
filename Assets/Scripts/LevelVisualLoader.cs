using UnityEngine;

public class LevelVisualLoader : MonoBehaviour
{
    private GameObject currentKitchen;

    private void Start()
    {
        LoadLevelVisuals();
    }

    public void LoadLevelVisuals()
    {
        LevelConfigSO config = KitchenGameManager.Instance.GetLevelConfigSO();
        if (config == null || config.kitchenPrefab == null)
            return;

        // Удаляем старую кухню
        if (currentKitchen != null)
            Destroy(currentKitchen);

        // Создаём новую
        currentKitchen = Instantiate(config.kitchenPrefab, Vector3.zero, Quaternion.identity);
    }
}
