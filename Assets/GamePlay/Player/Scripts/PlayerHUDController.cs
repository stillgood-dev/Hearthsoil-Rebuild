using UnityEngine;

public class PlayerHUDController : MonoBehaviour
{
    [Header("Meters")]
    [SerializeField] private PlayerMeterUI satietyMeter;
    [SerializeField] private PlayerMeterUI energyMeter;

    [Header("States")]
    [SerializeField] private PlayerNeedState satietyState;
    [SerializeField] private PlayerNeedState energyState;

    private void Update()
    {
        UpdateSatiety();
        UpdateEnergy();
    }

    private void UpdateSatiety()
    {
        if (satietyMeter == null || satietyState == null) return;
        satietyMeter.UpdateMeter(satietyState.Level);
    }

    private void UpdateEnergy()
    {
        if (energyMeter == null || energyState == null) return;
        energyMeter.UpdateMeter(energyState.Level);
    }
}
