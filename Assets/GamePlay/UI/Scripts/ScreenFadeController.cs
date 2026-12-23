using System.Collections;
using UnityEngine;

public class ScreenFadeController : MonoBehaviour
{
    [SerializeField] private GameObject screenFadeOverlay;
    [SerializeField] private CanvasGroup fade;

    private void Awake()
    {
        if (screenFadeOverlay == null || fade == null) return;
        screenFadeOverlay.SetActive(false);
        fade.alpha = 0f;
    }

    public IEnumerator FadeToBlack(float duration)
    {
        screenFadeOverlay.SetActive(true);
        yield return Fade(duration, 1f);
    }

    public IEnumerator FadeFromBlack(float duration)
    {
        yield return Fade(duration, 0f);
        screenFadeOverlay?.SetActive(false);
    }

    private IEnumerator Fade(float duration, float targetAlpha)
    {
        float elapsed = 0f;
        float startAlpha = fade.alpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            // how far between the transition, between 0 and 1
            float t = Mathf.Clamp01(elapsed / duration);
            // interpolate linearly between starting and target alpha
            fade.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            // pause coroutine, start again next frame (show it incrementally fade rather than fade all at once)
            yield return null;
        }

        fade.alpha = targetAlpha;
    }
}
