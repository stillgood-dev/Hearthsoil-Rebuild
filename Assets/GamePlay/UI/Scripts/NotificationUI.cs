using TMPro;
using UnityEngine;

public enum NotificationChoice
{
    None,
    Yes,
    No
}

public class NotificationUI : MonoBehaviour
{
    public enum NotificationType
    {
        Information,
        Confirmation
    }

    [Header("Notification Type")]
 
    [SerializeField] private NotificationType notificationType = NotificationType.Information;
    [SerializeField] private NotificationChoice currentChoice = NotificationChoice.None;

    public NotificationChoice CurrentChoice => currentChoice;

    [Header("UI References")]
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private GameObject notificationRoot;
    [SerializeField] private GameObject affirmativeTextGO;
    [SerializeField] private GameObject negativeTextGO;

    [Header("Prompts")]
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private TMP_Text affirmativeText;
    [SerializeField] private TMP_Text negativeText;
    

    private bool isOpen;
    public bool IsOpen => isOpen;

    private void Awake()
    {
        Hide();
    }

    public void Show(string message, NotificationType type = NotificationType.Information)
    {
        isOpen = true;
        notificationPanel.SetActive(true);
        notificationRoot.SetActive(true);
        notificationText.text = message;
        notificationType = type;
        currentChoice = NotificationChoice.None;

        affirmativeTextGO.SetActive(type == NotificationType.Confirmation);
        negativeTextGO.SetActive(type == NotificationType.Confirmation);

        if(type == NotificationType.Confirmation)
        {
            SelectChoice(NotificationChoice.Yes);
        }
        
    }

    private void SelectChoice(NotificationChoice choice)
    {
        currentChoice = choice;

        affirmativeText.text = choice == NotificationChoice.Yes ? "> Yes" : "Yes";
        negativeText.text = choice == NotificationChoice.No ? "> No" : "No";
    }

    public void Hide()
    {
        isOpen = false;
        notificationRoot.SetActive(false);
        notificationPanel.SetActive(false);
        affirmativeTextGO.SetActive(false);
        negativeTextGO.SetActive(false);    
       
    }

    public void MoveSelection(int direction)
    {
        if (direction > 0)
        { // move right
            SelectChoice(NotificationChoice.No);
            
        } else if (direction < 0)
        {
            // move left
            SelectChoice(NotificationChoice.Yes);
        }
    }
}