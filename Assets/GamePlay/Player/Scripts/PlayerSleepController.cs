using UnityEngine;

public class PlayerSleepController : MonoBehaviour
{
    [SerializeField] private PlayerActionState actionState;

    [SerializeField] private NotificationUI notificationUI;
    [SerializeField] private NotificationChoice sleepChoice = 
        NotificationChoice.None;

    private bool playerInSleepZone;
    private bool sleepPromptOpen;
    public bool PlayerInSleepZone => playerInSleepZone;
    public bool SleepPromptOpen => sleepPromptOpen;

    private void Awake()
    {
        if(!actionState) actionState = GetComponent<PlayerActionState>();
    }

    public void SetPlayerInSleepZone(bool inRange)
    {
        playerInSleepZone = inRange;
    }

    
    public void ShowSleepChoices()
    {
        if (!playerInSleepZone) return;
        if (notificationUI == null) return;

        sleepPromptOpen = true;
        notificationUI.Show("Are you ready to sleep?", 
                             NotificationUI.NotificationType.Confirmation);
        actionState.SetActionState(PlayerState.Notifying);

        
    }

    public void ConfirmSleepChoice()
    {
        if (!playerInSleepZone) return;
        if (notificationUI == null) return;

        sleepChoice = notificationUI.CurrentChoice;
        notificationUI.Hide();
        sleepPromptOpen = false;
        actionState.ClearActionState();
    }


    
}
