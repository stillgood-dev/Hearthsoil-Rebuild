using System.Collections;
using UnityEngine;

public class PlayerSleepController : MonoBehaviour
{
    [Header("Player Refs")]
    [SerializeField] private PlayerActionState actionState;
    [SerializeField] private PlayerNeedState energyState;

    [Header("UI")]
    [SerializeField] private ScreenFadeController fadeController;
    [SerializeField] private NotificationUI notificationUI;
    [SerializeField] private NotificationChoice sleepChoice = 
        NotificationChoice.None;

    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackScreenDuration = 2f;
    [SerializeField] private float energyToRestore = 100f;


    private bool playerInSleepZone;
    private bool sleepPromptOpen;
    public bool PlayerInSleepZone => playerInSleepZone;
    public bool SleepPromptOpen => sleepPromptOpen;

    private void Awake()
    {
        if(!actionState) actionState = GetComponent<PlayerActionState>();
        if (!fadeController) Debug.LogError("ScreenFadeController needs to be wired for", this);
        if (!notificationUI) Debug.LogError("NotificationUI needs to be wired for", this);
        if (!energyState) Debug.LogError("Energy State not wired for", this);
    }

    public void SetPlayerInSleepZone(bool inRange)
    {
        playerInSleepZone = inRange;
    }

    public bool ConfirmSleep()
    {
        if (!playerInSleepZone) return false;
        if (notificationUI == null) return false;
        if (sleepPromptOpen)
        {
            ConfirmSleepChoice();
        }
        else
        {
            ShowSleepChoices();
        }
        return true;
    }

    private void ConfirmSleepChoice()
    {
        if (notificationUI == null) return;

        sleepChoice = notificationUI.CurrentChoice;
        notificationUI.Hide();
        sleepPromptOpen = false;
        actionState.ClearActionState();

        if (sleepChoice == NotificationChoice.Yes)
        {
            Sleep();
        }
    }

    private void Sleep()
    {
        if (energyState == null)
        {
            Debug.Log("SleepController missing energy state!");
            return;
        }
        if (sleepChoice == NotificationChoice.None) return;
        if (sleepChoice == NotificationChoice.No) return;
        actionState.SetActionState(PlayerState.Sleeping);

        // sleeping animation here later

        StartCoroutine(SleepRoutine());
        
    }

    private IEnumerator SleepRoutine()
    {
        // wait for the fade to black
        yield return fadeController.FadeToBlack(fadeDuration);

        // advance the calendar one day
        WorldTimeController.Instance.AdvanceToNextDay();
        // restore energy meter
        energyState.Restore(energyToRestore);

        // stay in black for two seconds
        yield return new WaitForSeconds(blackScreenDuration);

        // wait for fade from black
        yield return fadeController.FadeFromBlack(fadeDuration);

        EndSleep();
    }

    public void EndSleep()
    {
        ClearSleepChoice();
        actionState.ClearActionState();
        // return to idle animation here
    }



    private void ShowSleepChoices()
    {
        sleepPromptOpen = true;
        notificationUI.Show("Are you ready to sleep?", 
                             NotificationUI.NotificationType.Confirmation);
        actionState.SetActionState(PlayerState.Notifying);

        
    }

    public void ClearSleepChoice()
    {
        sleepChoice = NotificationChoice.None;
    }


    
}
