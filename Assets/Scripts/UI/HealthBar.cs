using System.Collections;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private RectTransform healthFillRect;

    [Header("Visibility Settings")]
    [SerializeField] private bool fadeEnabled = true;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float visibleDuration = 2f;
    [SerializeField] private float fadeDuration = 0.25f;

    private Coroutine fadeCoroutine;

    private void Start()
    {
        health.HealthChanged += OnHealthChanged;

        UpdateHealthFill();

        if (fadeEnabled && canvasGroup != null)
            canvasGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        health.HealthChanged -= OnHealthChanged;
    }

    public void OnHealthChanged(float _)
    {
        UpdateHealthFill();

        if (fadeEnabled && canvasGroup != null)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            canvasGroup.alpha = 1f;
            fadeCoroutine = StartCoroutine(FadeOut());
        }
    }

    private void UpdateHealthFill()
    {
        if (healthFillRect == null)
            return;

        healthFillRect.localScale = new Vector3(
            health.CurrentHealthPercent,
            healthFillRect.localScale.y,
            healthFillRect.localScale.z
        );
    }

    private IEnumerator FadeOut()
    {
        if (canvasGroup == null) yield return null;

        yield return new WaitForSeconds(visibleDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(
                1f, 0f, elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        fadeCoroutine = null;
    }
}
