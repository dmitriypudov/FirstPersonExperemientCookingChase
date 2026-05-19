using System;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    public static event EventHandler OnAnyCut;

    public static new void ResetStaticData() => OnAnyCut = null;

    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public event EventHandler OnCut;

    [SerializeField]
    private CuttingRecipeSO[] cuttingRecipeSOArray;
    private int cuttingProgress;

    public override void Interact(IKitchenObjectPlayer player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject())
            {
                if (
                    player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject)
                )
                {
                    if (
                        plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO())
                    )
                        GetKitchenObject().DestroySelf();
                }
                if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                {
                    player.GetKitchenObject().SetKitchenObjectPlayer(this);
                    cuttingProgress = 0;
                    var recipe = GetCuttingRecipeSOWithInput(
                        GetKitchenObject().GetKitchenObjectSO()
                    );
                    OnProgressChanged?.Invoke(
                        this,
                        new IHasProgress.OnProgressChangedEventArgs
                        {
                            progressNormalized = (float)cuttingProgress / recipe.cuttingProgressMax,
                        }
                    );
                }
            }
        }
        else
        {
            if (player.HasKitchenObject())
            {
                if (
                    player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject)
                )
                {
                    if (
                        plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO())
                    )
                        GetKitchenObject().DestroySelf();
                }
            }
            else
            {
                GetKitchenObject().SetKitchenObjectPlayer(player);
            }
        }
    }

    public override void InteractAlternate(IKitchenObjectPlayer player)
    {
        if (HasKitchenObject() && HasRecipeWithInput(GetKitchenObject().GetKitchenObjectSO()))
        {
            cuttingProgress++;
            OnCut?.Invoke(this, EventArgs.Empty);
            OnAnyCut?.Invoke(this, EventArgs.Empty);
            var recipe = GetCuttingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
            OnProgressChanged?.Invoke(
                this,
                new IHasProgress.OnProgressChangedEventArgs
                {
                    progressNormalized = (float)cuttingProgress / recipe.cuttingProgressMax,
                }
            );
            if (cuttingProgress >= recipe.cuttingProgressMax)
            {
                var output = GetOutputForInput(GetKitchenObject().GetKitchenObjectSO());
                GetKitchenObject().DestroySelf();
                KitchenObject.SpawnKitchenObject(output, this);
            }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO input) =>
        GetCuttingRecipeSOWithInput(input) != null;

    private KitchenObjectSO GetOutputForInput(KitchenObjectSO input) =>
        GetCuttingRecipeSOWithInput(input)?.output;

    private CuttingRecipeSO GetCuttingRecipeSOWithInput(KitchenObjectSO input)
    {
        foreach (var recipe in cuttingRecipeSOArray)
            if (recipe.input == input)
                return recipe;
        return null;
    }
}
