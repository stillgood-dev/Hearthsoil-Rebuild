using UnityEngine;

public class PlayerCarryController : MonoBehaviour
{
    // Player
    [Header("Player References")]
    [SerializeField] private Transform holdAnchor;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ResourceChoiceController resourceChoiceController;
    [SerializeField] private Animator animator;
    [SerializeField] private InventoryManager inventoryManager;

    [Header("Player States")]
    [SerializeField] private PlayerActionState actionState;
    [SerializeField] private PlayerNeedState satietyState;
    [SerializeField] private PlayerNeedState energyState;

    // Carryable Object
    [Header("Object References")]
    [SerializeField] private CarryableObjectController carryableObjectController;
    [SerializeField] private bool isCarrying = false;
    [SerializeField] private SpriteRenderer carryingsr;
    [SerializeField] private string ogSortingLayer;
    [SerializeField] private int ogSortingOrder;

    [Header("UI References")]
    [SerializeField] private ResourceChoiceUI resourceChoiceUI;
    [SerializeField] private PlayerInventoryState inventoryState;
    [SerializeField] private NotificationUI notificationUI;

    // facing parameters so we can update the object's position in the world when the player is carrying
    [Header("Facing References")]
    [SerializeField] private FacingDirection facing;

    [Tooltip("Where the hold anchor rests by default relative to the player's feet pivot.")]
    [SerializeField] private Vector3 baseHoldPosition = new Vector3(0f, 0.75f, 0f);

    [Tooltip("Extra offset added when facing north.")]
    [SerializeField] private Vector3 northOffset = new Vector3(0f, 0.15f, 0f);

    [Tooltip("Extra offset added when facing south.")]
    [SerializeField] private Vector3 southOffset = new Vector3(0f, -0.10f, 0f);

    [Tooltip("Extra offset added when facing east.")]
    [SerializeField] private Vector3 eastOffset = new Vector3(0.20f, 0f, 0f);

    [Tooltip("Extra offset added when facing west.")]
    [SerializeField] private Vector3 westOffset = new Vector3(-0.20f, 0f, 0f);

    // Where the object should be dropped in the world
    [Header("Drop Offsets")]
    [Tooltip("Where the object will be dropped relative to player feet")]
    [SerializeField] private Vector3 dropNorth = new Vector3(0f, 0.20f, 0f);
    [SerializeField] private Vector3 dropSouth = new Vector3(0f, -0.05f, 0f);
    [SerializeField] private Vector3 dropEast = new Vector3(0.20f, 0f, 0f);
    [SerializeField] private Vector3 dropWest = new Vector3(-0.20f, 0f, 0f);

    // Blocking Layers
    [Header("Blocking Layers")]
    [SerializeField] private LayerMask dropBlockingLayer;

    [Header("Debug")]
    [SerializeField] private bool debug = false;

    public bool IsCarrying => isCarrying;

    private void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
        if (!actionState) actionState = GetComponent<PlayerActionState>();
        if (!playerController) playerController = GetComponent<PlayerController>();
        if (!inventoryState) inventoryState = GetComponent<PlayerInventoryState>();
        if (!resourceChoiceController) resourceChoiceController = GetComponent<ResourceChoiceController>();
        if (!inventoryManager) inventoryManager = GetComponent<InventoryManager>();
        if (!notificationUI)
        {
            Debug.LogError("NotificationUI not wired up for", this);
        }
        
        if (!satietyState)
        {
            Debug.LogError("PlayerNeedState for satiety not wired up", this);
            return;
        }
        if (!energyState)
        {
            Debug.LogError("PlayerNeedState for energy not wired up", this);
            return;
        }

        if (holdAnchor != null)
            baseHoldPosition = holdAnchor.localPosition;
    }

    // Always update the hold anchor and object sorting when carrying
    // use LateUpdate() to ensure the animator has finished evaluating
    private void LateUpdate()
    {
        facing = playerController.Facing;
        if (isCarrying)
        {
            AdjustHoldAnchor();
            AdjustObjectSorting();
        }
    }

    // -------------------------- PICK UP OBJECT --------------------------- //

    // bypass trigger colliders and directly pick up the object to carry it
    public void CarryFromInventory(CarryableObjectController obj)
    {
        if (obj == null) return;

        obj.SetCarryController(this);
        GetCarryableObject(obj);
        PickUpObject();
    }

    // first interaction loop
    private void PickUpObject()
    {
        if (actionState.IsBusy && actionState.State != PlayerState.Carrying) return;
        if (carryableObjectController == null) return;

        BeginCarry();
    }


    // ------------------ CARRY OBJECT --------------------------------- //
    // set object reference
    public void GetCarryableObject(CarryableObjectController obj)
    {
        if (isCarrying) return; // do not override carryableObjectController with another object if you walk into its interact zone
        carryableObjectController = obj;
    }

    // clear object reference if not carrying
    public void ClearCarryableObject(CarryableObjectController obj)
    {
        if (isCarrying) return;
        if (carryableObjectController != null && carryableObjectController == obj)
        {
            carryableObjectController = null;
        }
    }


    // interact button
    public bool Carry()
    {
        
        if (carryableObjectController == null) return false;
        if (holdAnchor == null) return false;
        if (resourceChoiceController == null) return false;
        if (notificationUI == null) return false;

        // notification menu already open?
        if (notificationUI.IsOpen)
        {
            notificationUI.Hide();
            actionState.SetActionState(PlayerState.Carrying);
            return true;
        }

        // choice menu already open?
        if (resourceChoiceController.IsOpen)
        {
            resourceChoiceController.HandleResourceChoice();
            return true;
        }

        if (isCarrying)
        {
            resourceChoiceController.ShowResourceChoices(carryableObjectController);
            return true; // stop here
        }

        PickUpObject();
        return true;

    }

    // for passing to other PlayerController scripts
    public bool StartCarrying(CarryableObjectController obj)
    {
        if (obj == null) return false;
        if (holdAnchor == null) return false;
        if (isCarrying) return false;

        carryableObjectController = obj;

        playerController.FaceSouth();

        BeginCarry();

        return true;
    }

    private void BeginCarry()
    {
        animator.SetBool("IsCarrying", true);
        actionState.SetActionState(PlayerState.Carrying);

        // Set this BEFORE disabling the object's trigger collider.
        // Otherwise OnTriggerExit2D can clear our object reference.
        isCarrying = true;

        carryingsr = carryableObjectController.HeldSR;

        if (carryingsr != null)
        {
            ogSortingLayer = carryingsr.sortingLayerName;
            ogSortingOrder = carryingsr.sortingOrder;
        }

        carryableObjectController.CarryObject(holdAnchor);
    }

    // adjust the hold anchor as the player moves
    private void AdjustHoldAnchor()
    {
        if (holdAnchor == null) return;

        Vector3 facingOffset = Vector3.zero;

        switch (facing)
        {
            case FacingDirection.North:
                facingOffset = northOffset;
                break;

            case FacingDirection.South:
                facingOffset = southOffset;
                break;

            case FacingDirection.East:
                facingOffset = eastOffset;
                break;

            case FacingDirection.West:
                facingOffset = westOffset;
                break;
        }

        holdAnchor.localPosition = baseHoldPosition + facingOffset;

    }

    // adjust the object sorting position and layer when the player is carrying
    private void AdjustObjectSorting()
    {
        if (carryableObjectController == null) return;
        if (carryingsr == null) return;

        carryingsr.sortingLayerName = "Characters";

        if(facing == FacingDirection.South)
        {
            carryingsr.sortingOrder = 100;
        } else
        {
            carryingsr.sortingOrder = -100;
        }
    }

    // -------------------------- STORE OBJECT ------------------------- //
    public void StoreObject()
    {
        if (carryableObjectController == null) return;
        if (inventoryManager == null) return;
        if (carryingsr == null) return;
        if (notificationUI == null) return;

        ResourceType resource = carryableObjectController.ReceivableController.ResourceType;
        // bail out if there's no space to store
        if (inventoryManager.GetAvailableSpace(resource) <= 0)
        {
            actionState.SetActionState(PlayerState.Notifying);
            string resourceNamePlural = 
                carryableObjectController.ReceivableController.ResourceData.resourceNamePlural;
            notificationUI.Show($"There's no more room for {resourceNamePlural.ToLower()}!");
            return;
        }

        // add resource and destroy the object only if successfully added (returns a value > 0)
        if (inventoryManager.AddResource(resource) <= 0) return;

        carryableObjectController.DestroyObject();

        EndCarry();

    }

    // ------------------------- EAT OBJECT --------------------------------- //
    public void EatObject()
    {
        if (carryableObjectController == null) return;
        if (satietyState == null) return;
        if (carryingsr == null) return;

        float satietyPoints = carryableObjectController.ReceivableController.SatietyRestoration;
        satietyState.Restore(satietyPoints);

        float energyPoints = carryableObjectController.ReceivableController.EnergyRestoration;
        energyState.Restore(energyPoints);

        carryableObjectController.DestroyObject();
        EndCarry();
    }


    // ------------------------ DROP OBJECT ------------------------------ //

    // second interaction loop -- drop the object and restore original object parameters
    public void DropObject()
    {
        if (carryableObjectController == null) return;

        Vector3 dropPosition = transform.position + GetDropOffset();

       
        if (IsDropPositionBlocked(dropPosition))
        {
            // show debug log until I create notification for forbidden actions
            Debug.Log("Can't drop here!");
            return;
        } 

        RestoreObjectSorting();

        carryableObjectController.DropObject(dropPosition);

        EndCarry();

    }

    private Vector3 GetDropOffset()
    {
        switch (facing)
        {
            case FacingDirection.North:
                return dropNorth;

            case FacingDirection.South:
                return dropSouth;

            case FacingDirection.East:
                return dropEast;

            case FacingDirection.West:
                return dropWest;

            default:
                return Vector3.zero;
        }
    }

    private bool IsDropPositionBlocked(Vector3 dropPosition)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            dropPosition,
            0.25f,
            dropBlockingLayer
        );

        foreach (Collider2D hit in hits)
        {
            if(debug)
             Debug.Log($"Drop check hit: {hit.name}, trigger: {hit.isTrigger}");
            return true;
        }

        return false;
    }

    

    // restore the object's sorting layer and order
    private void RestoreObjectSorting()
    {
        if (carryingsr == null) return;
        carryingsr.sortingLayerName = ogSortingLayer;
        carryingsr.sortingOrder = ogSortingOrder;

    }

    // --------------- COMPLETE CARRYING SEQUENCE ------------------------- //
    private void EndCarry()
    {
        actionState.ClearActionState();
        animator.SetBool("IsCarrying", false);

        isCarrying = false;
        carryableObjectController = null;
        carryingsr = null;
    }



}
