using UnityEngine;

public class BedInteractController : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerSleepController sleepController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        sleepController = other.GetComponent<PlayerSleepController>();
        sleepController?.SetPlayerInSleepZone(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        sleepController?.SetPlayerInSleepZone(false);
        sleepController?.ClearSleepChoice();
        sleepController = null;
    }
}
