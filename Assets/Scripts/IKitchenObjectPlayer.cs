using UnityEngine;

public interface IKitchenObjectPlayer
{
    Transform GetKitchenObjectFollowTransform();
    void SetKitchenObject(KitchenObject kitchenObject);
    KitchenObject GetKitchenObject();
    void ClearKitchenObject();
    bool HasKitchenObject();
    bool IsWalking();
    Transform transform { get; }
}
