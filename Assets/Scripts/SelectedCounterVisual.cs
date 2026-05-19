using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField]
    private BaseCounter baseCounter;

    [SerializeField]
    private GameObject[] visualGameObjectArray;

    private IKitchenObjectPlayer player;

    private void Start()
    {
        // Ищем игрока через интерфейс (можно через тег или синглтон FPSPlayerInteraction)
        player = FindObjectOfType<FPSPlayerInteraction>() as IKitchenObjectPlayer;
        if (player == null)
            player = FindObjectOfType<Player>() as IKitchenObjectPlayer;

        if (player == null)
        {
            Debug.LogError("SelectedCounterVisual: No player found!");
            return;
        }

        // Подписываемся на событие выбора счётчика. Сделаем свою систему или используем существующую.
        // В FPSPlayerInteraction добавим событие. Но проще пока переделать: проверять выбранный счётчик в Update.
        // Для простоты переделаем на Update (не оптимально, но работает).
        // Либо если у FPSPlayerInteraction есть событие, используем его.
        // Пока реализуем через Update.
    }

    private void Update()
    {
        if (player == null)
            return;
        BaseCounter selected = null;
        // Здесь нужно получить выбранный счётчик от игрока. Предположим, у FPSPlayerInteraction есть свойство SelectedCounter.
        if (player is FPSPlayerInteraction fps)
            selected = fps.GetSelectedCounter();
        else if (player is Player oldPlayer)
            selected = oldPlayer.GetSelectedCounter(); // нужно добавить метод в Player

        if (selected == baseCounter)
            Show();
        else
            Hide();
    }

    private void Show()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray)
            visualGameObject.SetActive(true);
    }

    private void Hide()
    {
        foreach (GameObject visualGameObject in visualGameObjectArray)
            visualGameObject.SetActive(false);
    }
}
