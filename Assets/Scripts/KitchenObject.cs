using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField]
    private KitchenObjectSO kitchenObjectSO;
    private IKitchenObjectPlayer kitchenObjectPlayer;

    public KitchenObjectSO GetKitchenObjectSO() => kitchenObjectSO;

    public void SetKitchenObjectPlayer(IKitchenObjectPlayer kitchenObjectPlayer)
    {
        if (this.kitchenObjectPlayer != null)
            this.kitchenObjectPlayer.ClearKitchenObject();
        this.kitchenObjectPlayer = kitchenObjectPlayer;
        if (kitchenObjectPlayer.HasKitchenObject())
            Debug.LogError("IKitchenObjectPlayer already has a KitchenObject!");
        kitchenObjectPlayer.SetKitchenObject(this);
        transform.parent = kitchenObjectPlayer.GetKitchenObjectFollowTransform();
        transform.localPosition = Vector3.zero;
    }

    public IKitchenObjectPlayer GetKitchenObjectPlayer() => kitchenObjectPlayer;

    public void DestroySelf()
    {
        kitchenObjectPlayer.ClearKitchenObject();
        Destroy(gameObject);
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if (this is PlateKitchenObject)
        {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        }
        plateKitchenObject = null;
        return false;
    }

    public static KitchenObject SpawnKitchenObject(
        KitchenObjectSO kitchenObjectSO,
        IKitchenObjectPlayer kitchenObjectPlayer
    )
    {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab);
        KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();
        kitchenObject.SetKitchenObjectPlayer(kitchenObjectPlayer);
        return kitchenObject;
    }
}
