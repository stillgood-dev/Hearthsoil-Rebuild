using UnityEngine;

public class PlayerBasketController : MonoBehaviour
{

    [Header("Player References")]
    [SerializeField] private PlayerActionState actionState;
    [SerializeField] private InventoryManager inventoryManager;

    [Header("Notifications")]
    [SerializeField] private NotificationUI notificationUI;

    private void Awake()
    {
        if (!inventoryManager) inventoryManager = GetComponent<InventoryManager>();
        if (!notificationUI)
        {
            Debug.LogError("Notification UI not wired up for", this);
            return;
        }
    }

    // TODO: Finalize basket collection logic
    public bool StoreInBasket(ReceivableObjectController obj)
    {
        if (obj == null) return false;
        if (notificationUI == null) return false;

        if (obj.ResourceData == null || !obj.ResourceData.canStoreInBasket)
            return false;

        ResourceType resource = obj.ResourceType;
        if (inventoryManager.GetAvailableSpace(resource) <= 0)
        {
            Debug.Log("No room in Satchel!");
            return false;
        }

        // add resource and destroy the object only if successfully added (returns a value > 0)
        if (inventoryManager.AddResource(resource) <= 0) return false;

        // finalize logic
        
        return true;

    }

   
}
