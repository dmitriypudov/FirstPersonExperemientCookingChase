using System;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    public event EventHandler OnPlayerGrabbedObject;

    [SerializeField]
    private KitchenObjectSO kitchenObjectSO;

    public override void Interact(IKitchenObjectPlayer player)
    {
        Debug.Log("ContainerCounter Interact called");
        if (!player.HasKitchenObject())
        {
            if (kitchenObjectSO == null)
            {
                Debug.LogError("kitchenObjectSO is null");
                return;
            }
            if (kitchenObjectSO.prefab == null)
            {
                Debug.LogError($"kitchenObjectSO {kitchenObjectSO.name} has no prefab assigned!");
                return;
            }
            KitchenObject.SpawnKitchenObject(kitchenObjectSO, player);
            OnPlayerGrabbedObject?.Invoke(this, EventArgs.Empty);
        }
    }
}
