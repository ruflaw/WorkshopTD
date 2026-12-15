using System;
using UnityEngine;
using UnityEngine.UI;

public class CooldownButton : MonoBehaviour
{
    [SerializeField] private float cooldownDuration = 10f;
    [SerializeField] private Image spriteFillRect;

    public float CurrentCooldownTimer => cooldownTimer;

    private float cooldownTimer = 0f;
    public bool CooldownStarted => cooldownTimer > 0f;
    public bool CooldownFinished => cooldownTimer <= 0f;

    public event Action OnCooldownFinished;

    private bool eventSent = true;

    private void Awake()
    {
        spriteFillRect.type = Image.Type.Filled;
        UpdateCooldownVisual();
    }

    private void Update()
    {
        if (eventSent)
            return;

        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        UpdateCooldownVisual();

        if (CooldownFinished)
        {
            eventSent = true;
            OnCooldownFinished?.Invoke();
        }
    }

    public void StartCooldown()
    {
        eventSent = false;
        cooldownTimer = Mathf.Max(0f, cooldownDuration);

        UpdateCooldownVisual();
    }

    private void UpdateCooldownVisual()
    {
        spriteFillRect.enabled = CooldownStarted;

        spriteFillRect.fillAmount = cooldownDuration > 0f
            ? Mathf.Clamp01(cooldownTimer / cooldownDuration)
            : 0f;
    }
}
