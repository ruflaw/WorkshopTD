using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;

    [Header("Fill Settings")]
    [SerializeField] private bool useImageFill = false;
    [SerializeField] private RectTransform healthFillRect;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private float lerpDuration = 0.25f;

    [Header("Visibility Settings")]
    [SerializeField] private bool fadeEnabled = true;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float visibleDuration = 2f;
    [SerializeField] private float fadeDuration = 0.25f;

    private Coroutine fadeCoroutine;
    private Coroutine lerpCoroutine;
    private float currentTargetPercent;

    private void Start()
    {
        health.HealthChanged += OnHealthChanged;
        currentTargetPercent = health.CurrentHealthPercent;
        SetHealthFill(currentTargetPercent);

        if (fadeEnabled && canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        health.HealthChanged -= OnHealthChanged;
    }

    public void OnHealthChanged(float _)
    {
        if (lerpCoroutine != null)
        {
            StopCoroutine(lerpCoroutine);
            SetHealthFill(currentTargetPercent);
        }

        currentTargetPercent = health.CurrentHealthPercent;
        lerpCoroutine = StartCoroutine(LerpHealthFill(currentTargetPercent));

        if (fadeEnabled && canvasGroup != null)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            canvasGroup.alpha = 1f;
            fadeCoroutine = StartCoroutine(FadeOut());
        }
    }

    private IEnumerator LerpHealthFill(float targetPercent)
    {
        float startPercent = GetCurrentFill();
        float elapsed = 0f;

        while (elapsed < lerpDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / lerpDuration);
            SetHealthFill(Mathf.Lerp(startPercent, targetPercent, t));
            yield return null;
        }

        SetHealthFill(targetPercent);
        lerpCoroutine = null;
    }

    private float GetCurrentFill()
    {
        if (useImageFill)
            return healthFillImage != null ? healthFillImage.fillAmount : 0f;

        return healthFillRect != null ? healthFillRect.localScale.x : 0f;
    }

    private void SetHealthFill(float percent)
    {
        if (useImageFill)
        {
            if (healthFillImage == null) return;
            healthFillImage.fillAmount = percent;
        }
        else
        {
            if (healthFillRect == null) return;
            healthFillRect.localScale = new Vector3(
                percent,
                healthFillRect.localScale.y,
                healthFillRect.localScale.z
            );
        }
    }

    private IEnumerator FadeOut()
    {
        if (canvasGroup == null) yield break;

        yield return new WaitForSeconds(visibleDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        fadeCoroutine = null;
    }
}
