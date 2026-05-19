using UnityEngine;

public class FPSPlayerInteraction : MonoBehaviour, IKitchenObjectPlayer
{
    public static FPSPlayerInteraction Instance { get; private set; }

    [SerializeField]
    private LayerMask countersLayerMask;

    [SerializeField]
    private Transform kitchenObjectHoldPoint;

    private BaseCounter selectedCounter;
    private KitchenObject kitchenObject;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        HandleInteractions();
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (selectedCounter != null)
                selectedCounter.Interact(this);
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (selectedCounter != null)
                selectedCounter.InteractAlternate(this);
        }
    }

    private void HandleInteractions()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, 2f, countersLayerMask))
        {
            BaseCounter counter = hit.collider.GetComponent<BaseCounter>();
            if (counter != selectedCounter)
                SetSelectedCounter(counter);
        }
        else
        {
            if (selectedCounter != null)
                SetSelectedCounter(null);
        }
    }

    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;
    }

    // --- IKitchenObjectPlayer implementation ---
    public Transform GetKitchenObjectFollowTransform() => kitchenObjectHoldPoint;

    public void SetKitchenObject(KitchenObject kitchenObject) => this.kitchenObject = kitchenObject;

    public KitchenObject GetKitchenObject() => kitchenObject;

    public void ClearKitchenObject() => kitchenObject = null;

    public bool HasKitchenObject() => kitchenObject != null;

    public bool IsWalking() => Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;

    public BaseCounter GetSelectedCounter()
    {
        return selectedCounter;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
