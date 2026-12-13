using UnityEngine;

public class PlayerNeedState : MonoBehaviour
{
    [Header("Need State")]
    [SerializeField, Range(0, 100f)] private float level = 100f;
    [SerializeField] private float depletionPerHour = 5f;

    public float Level => level;

    private void Start()
    {
        // subscribe a method to an event class
        // Whenever WorldTimeController invokes OnTimeElapsed,
        // automatically call DepleteOverTime and pass its elapsed hours
        if (WorldTimeController.Instance != null)
            WorldTimeController.Instance.OnTimeElapsed += DepleteOverTime;
    }

    public void DepleteOverTime(float elapsedHours)
    {
        Deplete(elapsedHours * depletionPerHour);
    }

    public void Deplete(float amount)
    {
        level = Mathf.Clamp(level - amount, 0f, 100f);
    }

    public void Restore(float amount)
    {
        level = Mathf.Clamp(level + amount, 0f, 100f);
    }

    private void OnDestroy()
    {
        // if another WorldTimeController exists, don't call DepleteOverTime
        if (WorldTimeController.Instance != null)
            WorldTimeController.Instance.OnTimeElapsed -= DepleteOverTime;
    }
}
