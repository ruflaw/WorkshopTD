using System;
using UnityEngine;

public class CooldownButton : MonoBehaviour
{
    [SerializeField] private float cooldownDuration = 10f;
    
    private float cooldownTimer = 0f;
    public bool CooldownStarted => cooldownTimer >= 0f;
    public bool CooldownFinished => cooldownTimer <= 0f;
    public event Action OnCooldownFinished;

    private bool eventSent = false;

    private void Update()
    {
        cooldownTimer = Mathf.Max(-1f, cooldownTimer - Time.deltaTime);
        if (!eventSent && CooldownFinished)
        {
            eventSent = true;
            OnCooldownFinished?.Invoke();
        }
    }

    public void StartCooldown()
    {
        eventSent = false;
        cooldownTimer = cooldownDuration;
    }
}
