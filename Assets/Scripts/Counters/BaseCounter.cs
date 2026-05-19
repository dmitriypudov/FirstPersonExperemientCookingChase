using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjectPlayer
{
    public static event EventHandler OnAnyObjectPlacedHere;

    public static void ResetStaticData()
    {
        OnAnyObjectPlacedHere = null;
    }

    [SerializeField]
    private Transform counterTopPoint;
    private KitchenObject kitchenObject;

    public virtual void Interact(IKitchenObjectPlayer player)
    {
        Debug.LogError("BaseCounter.Interact();");
    }

    public virtual void InteractAlternate(IKitchenObjectPlayer player) { }

    // --- Реализация интерфейса IKitchenObjectPlayer (для счётчиков) ---
    public Transform GetKitchenObjectFollowTransform() => counterTopPoint;

    public void SetKitchenObject(KitchenObject kitchenObject) => this.kitchenObject = kitchenObject;

    public KitchenObject GetKitchenObject() => kitchenObject;

    public void ClearKitchenObject() => kitchenObject = null;

    public bool HasKitchenObject() => kitchenObject != null;

    public bool IsWalking() => false; // счётчики не ходят
}
