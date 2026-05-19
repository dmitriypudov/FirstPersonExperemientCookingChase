using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public static DeliveryCounter Instance { get; private set; }

    private void Awake() => Instance = this;

    public override void Interact(IKitchenObjectPlayer player)
    {
        if (
            player.HasKitchenObject()
            && player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plate)
        )
        {
            DeliveryManager.Instance.DeliverRecipe(plate);
            player.GetKitchenObject().DestroySelf();
        }
    }
}
