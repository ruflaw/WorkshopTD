using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 10f;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    
    public bool IsAlive => currentHealth != 0f;

    public float CurrentHealthPercent => currentHealth / maxHealth;

    public event Action OnDeath;
    public event Action<float> OnDamageTaken; // Float is the damage amount
    public event Action<float> HealthChanged; // Float is the new health value

    private float currentHealth;

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        
        HealthChanged?.Invoke(currentHealth);
        OnDamageTaken?.Invoke(damage);
        
        if (currentHealth == 0f)        
            OnDeath?.Invoke();
    }
}
