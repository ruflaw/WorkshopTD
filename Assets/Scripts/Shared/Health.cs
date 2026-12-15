using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 10f;
    public bool invincible = false;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    
    public bool IsAlive => currentHealth != 0f;

    public float CurrentHealthPercent => currentHealth / maxHealth;

    public event Action OnDeath;
    public event Action<float> OnDamageTaken; // Float is the damage amount
    public event Action<float> HealthChanged; // Float is the new health value

    private float _currentHealth;

    public float currentHealth
    {
        get => _currentHealth;
        set
        {
            _currentHealth = Mathf.Clamp(value, 0f, maxHealth);
            HealthChanged?.Invoke(_currentHealth);
            
            if (_currentHealth == 0f)        
                OnDeath?.Invoke();
        }
    }

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        if (!invincible)
            currentHealth -= damage;
        
        OnDamageTaken?.Invoke(damage);
    }

    public void Kill()
    {
        TakeDamage(99999999999);
    }
}
