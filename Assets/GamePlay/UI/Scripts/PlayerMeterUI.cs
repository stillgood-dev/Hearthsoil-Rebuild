using UnityEngine;
using UnityEngine.UI;

public class PlayerMeterUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image meter;

    [Header("Sprites")]
    [SerializeField] private Sprite[] meterSprites;

    public void UpdateMeter(float level)
    {
        if (meter == null || meterSprites == null || meterSprites.Length == 0) return;

        // ---- calculate which index to use ---- //
        float proportion = Mathf.Clamp01(level / 100f);
        int maxIndex = meterSprites.Length - 1;

        // round up to nearest integer
        int index = Mathf.CeilToInt(proportion * maxIndex);

        meter.sprite = meterSprites[index];
    }
}
