using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerActionState actionState;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float slowSpeed = 0.5f;
    private Vector2 movementInput;
    private Rigidbody2D rb; // must be Dynamic to work with Unity 2D Physics
    [SerializeField] private FacingDirection facing;
    public FacingDirection Facing => facing;

    [Header("Animator Parameters")]
    private Animator animator;
    [SerializeField] private string facingX = "X";
    [SerializeField] private string facingY = "Y";
    [SerializeField] private string lastFacingX = "LastX";
    [SerializeField] private string lastFacingY = "LastY";
    [SerializeField] private string speedParam = "Speed";

    private const float FaceDeadZone = 0.1f;

    [Header("UI References")]
    [SerializeField] private ResourceChoiceUI resourceChoiceUI;
    [SerializeField] private NotificationUI notificationUI;

    [Header("Debug")]
    [SerializeField] private bool showDebugMessages;
    [SerializeField] private bool debugIsMoving;

    public bool IsMoving { get; private set; }

    public void FaceNorth() => SetFacingDirection(0, 1);
    public void FaceSouth() => SetFacingDirection(0, -1);
    public void FaceEast() => SetFacingDirection(1, 0);
    public void FaceWest() => SetFacingDirection(-1, 0);



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        actionState = GetComponent<PlayerActionState>();

        // Default to south on startup
        animator.SetFloat(lastFacingX, 0f);
        animator.SetFloat(lastFacingY, -1f);
        animator.SetFloat(facingX, 0f);
        animator.SetFloat(facingY, -1f);

        facing = FacingDirection.South;

        if (!resourceChoiceUI)
            resourceChoiceUI = GetComponentInChildren<ResourceChoiceUI>(true);

        if(!notificationUI)
            notificationUI = GetComponentInChildren<NotificationUI>(true);
    }

    private void Update()
    {
        if (!animator) return;

        // force player to per direction idle if movement locked
        if (actionState.LockMovement)
        {
            IsMoving = false;
            debugIsMoving = false;

            animator.SetFloat(speedParam, 0f);
            animator.SetFloat(facingX, animator.GetFloat(lastFacingX));
            animator.SetFloat(facingY, animator.GetFloat(lastFacingY));
            return;
        }

        

        float x = movementInput.x;
        float y = movementInput.y;
        // moving when input.x or input.y > 0
        bool moving = Mathf.Abs(x) > FaceDeadZone || Mathf.Abs(y) > FaceDeadZone;
        IsMoving = moving;
        debugIsMoving = moving;

        int faceX = 0;
        int faceY = -1;

        // keep north and south facing if diagonal ties
        if (moving)
        {
            if (y < -FaceDeadZone)
            {
                faceX = 0;
                faceY = -1;
            }
            else if (y > FaceDeadZone)
            {
                faceX = 0;
                faceY = 1;
            }
            else if (x > FaceDeadZone)
            {
                faceX = 1;
                faceY = 0;
            }
            else if (x < -FaceDeadZone)
            {
                faceX = -1;
                faceY = 0;
            }

            animator.SetFloat(lastFacingX, faceX);
            animator.SetFloat(lastFacingY, faceY);
            animator.SetFloat(facingX, faceX);
            animator.SetFloat(facingY, faceY);

            // Set facing direction so other scripts can read which direction the player is facing
            if (faceY == 1)
            {
                facing = FacingDirection.North;
            }
            else if (faceY == -1)
            {
                facing = FacingDirection.South;
            }
            else if (faceX == 1)
            {
                facing = FacingDirection.East;
            }
            else if (faceX == -1)
            {
                facing = FacingDirection.West;
            }
        }
        else
        {
            animator.SetFloat(facingX, animator.GetFloat(lastFacingX));
            animator.SetFloat(facingY, animator.GetFloat(lastFacingY));
        }

        animator.SetFloat(speedParam, moving ? 1f : 0f);

    }

    private void FixedUpdate()
    {
        // force stop movement if movement locked
        if (actionState.LockMovement)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        // use slow speed when wading
        float currentSpeed = actionState.SlowSpeed ? slowSpeed : moveSpeed;

        Vector2 move = movementInput;

        if (move.sqrMagnitude > 1f)
            move = move.normalized;
        // move player
        rb.linearVelocity = move * currentSpeed;
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        // Navigate resource choice instead of moving player
        if (resourceChoiceUI != null && resourceChoiceUI.IsOpen)
        {
            if (input.x > 0.5f)
            {
                resourceChoiceUI.MoveSelection(1);
            }
            else if (input.x < -0.5f)
            {
                resourceChoiceUI.MoveSelection(-1);
            }

            movementInput = Vector2.zero;
            return;
        }

        // Navigate notification choice instead of moving player
        if(notificationUI != null && notificationUI.IsOpen)
        {
            if (input.x > 0.5f)
            {
                notificationUI.MoveSelection(1);
            }
            else if (input.x < -0.5f)
            {
                notificationUI.MoveSelection(-1);
            }

            movementInput = Vector2.zero;
            return;
        }

        movementInput = input;

        if (showDebugMessages)
            Debug.Log($"Move Input: {movementInput}");
    }

    public void SetFacingDirection(int x, int y)
    {
        animator.SetFloat(facingX, x);
        animator.SetFloat(facingY, y);
        animator.SetFloat(lastFacingX, x);
        animator.SetFloat(lastFacingY, y);

        if (y > 0)
        {
            facing = FacingDirection.North;
        }
        else if (y < 0)
        {
            facing = FacingDirection.South;
        }
        else if (x > 0)
        {
            facing = FacingDirection.East;
        }
        else if (x < 0)
        {
            facing = FacingDirection.West;
        }
    }




}