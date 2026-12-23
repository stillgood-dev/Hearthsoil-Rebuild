using UnityEngine;

public enum PlayerState
{
    Free,
    Wading, // walking through tall grass, water, etc.
    Receiving,
    Chopping,
    Carrying,
    Macheting,
    Hoeing,
    Tilling, // walking while hoeing
    Notifying,
    Dialogue,
    Sleeping,
    Inventory
}

public class PlayerActionState : MonoBehaviour
{
    [SerializeField] PlayerState state = PlayerState.Free;
    public PlayerState State => state;

    // flag to determine if we are busy with another action
    public bool IsBusy =>
        state == PlayerState.Receiving ||
        state == PlayerState.Chopping ||
        state == PlayerState.Dialogue ||
        state == PlayerState.Macheting ||
        state == PlayerState.Hoeing ||
        state == PlayerState.Tilling ||
        state == PlayerState.Carrying ||
        state == PlayerState.Notifying ||
        state == PlayerState.Sleeping ||
        state == PlayerState.Inventory;

    public bool LockMovement =>
        state == PlayerState.Receiving ||
        state == PlayerState.Chopping ||
        state == PlayerState.Macheting ||
        state == PlayerState.Hoeing ||
        state == PlayerState.Notifying ||
        state == PlayerState.Inventory ||
        state == PlayerState.Sleeping ||
        state == PlayerState.Dialogue;

    public bool SlowSpeed =>
        state == PlayerState.Wading;


    // other scripts can set states
    public void SetActionState(PlayerState newState)
    {
        state = newState;
    }

    // other scripts can can clear states
    public void ClearActionState()
    {
        state = PlayerState.Free;
    }
}
