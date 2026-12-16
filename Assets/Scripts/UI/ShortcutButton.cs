using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShortcutButton : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public InputActionReference spawnAction;
    public bool facePlaceable = true;

    [SerializeField] private TextMeshProUGUI shortcutText;
    [SerializeField] private Image activationRect;

    [Header("Activation Flash Settings")]
    [SerializeField] private Color validColor = Color.green;
    [SerializeField] private Color invalidColor = Color.red;
    [SerializeField] private float popInDuration = 0.05f;
    [SerializeField] private float fadeOutDuration = 0.2f;

    private Coroutine flashCoroutine;

    private void Start()
    {
        shortcutText.richText = true;
        SetActivationAlpha(0f);
        UpdateShortcutButtonLabel();
    }

    private void Update()
    {
        UpdateShortcutButtonLabel();
    }

    public void TriggerActivationFlash(bool canActivate)
    {
        if (activationRect == null) return;

        // Apply green or red RGB while keeping the current alpha so transitions stay smooth
        Color targetColor = canActivate ? validColor : invalidColor;
        targetColor.a = activationRect.color.a;
        activationRect.color = targetColor;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // Quickly pop alpha toward 1
        float elapsed = 0f;
        float startAlpha = activationRect.color.a;

        while (elapsed < popInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / popInDuration);
            SetActivationAlpha(Mathf.Lerp(startAlpha, 0.75f, t));
            yield return null;
        }
        SetActivationAlpha(1f);

        // Quickly lerp alpha back to 0
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            SetActivationAlpha(Mathf.Lerp(0.75f, 0f, t));
            yield return null;
        }
        SetActivationAlpha(0f);

        flashCoroutine = null;
    }

    private void SetActivationAlpha(float alpha)
    {
        if (activationRect == null) return;

        Color c = activationRect.color;
        c.a = alpha;
        activationRect.color = c;
    }

    private void UpdateShortcutButtonLabel()
    {
        if (spawnAction != null && spawnAction.action != null)
        {
            string buttonName = spawnAction.action.GetBindingDisplayString();
            string prefabName = "";

            if (prefabToSpawn != null)
            {
                var cost = prefabToSpawn.GetComponent<Cost>().cost;
                if (cost != 0f)
                {
                    prefabName += cost.ToString() + "<sprite=0> ";
                }
            }

            if (TryGetComponent<CooldownButton>(out var cooldownButton))
            {
                var current = cooldownButton.CurrentCooldownTimer;
                if (current <= 0f)
                {
                    prefabName += "Available ";
                }
                else
                {
                    prefabName += cooldownButton.CurrentCooldownTimer.ToString("F3") + "s ";
                }
            }

            shortcutText.text = prefabName + "\n(" + buttonName + ")";
        }
    }
}
