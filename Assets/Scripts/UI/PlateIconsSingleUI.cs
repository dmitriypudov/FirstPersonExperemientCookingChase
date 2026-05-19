using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlateIconSingleUI : MonoBehaviour {

    [SerializeField] private Image image;
    


    public void SetKitchenObjectSO(KitchenObjectSO kitchenObjectSO) {
        image.sprite = kitchenObjectSO.sprite;

    }

}
