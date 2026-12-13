using UnityEngine;

public class PlayerExertionController : MonoBehaviour
{
    [Header("Needs")]
    [SerializeField] private PlayerNeedState energyState;
    [SerializeField] private PlayerNeedState satietyState;

    [Header("Depletion Rates")]
    [SerializeField] private float energyDepletionRate = 1f;
    [SerializeField] private float satietyDepletionRate = 0.25f;

    public void ApplyExertion(float baseCost, float multiplier = 1f)
    {
        float exertion = baseCost * multiplier;
        energyState.Deplete(exertion * energyDepletionRate);
        satietyState.Deplete(exertion * satietyDepletionRate);
    }
}
