using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlashRedOnDamageTakenImage : MonoBehaviour
{
    [SerializeField] private Image imgComp;
    [SerializeField] private Health health;
    [SerializeField] private float lerpDuration = 0.25f;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Start()
    {
        originalColor = imgComp.color;
        health.OnDamageTaken += OnDamageTakenCallback;
    }

    private void OnDamageTakenCallback(float dmg)
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRed());
    }

    private IEnumerator FlashRed()
    {
        float elapsed = 0f;

        Color flashColor = Color.red;
        flashColor.a = originalColor.a;

        imgComp.color = flashColor;

        while (elapsed < lerpDuration)
        {
            elapsed += Time.deltaTime;

            imgComp.color = Color.Lerp(
                flashColor,
                originalColor,
                elapsed / lerpDuration
            );

            yield return null;
        }

        imgComp.color = originalColor;
        flashCoroutine = null;
    }

    private void OnDestroy()
    {
        health.OnDamageTaken -= OnDamageTakenCallback;
    }
}
