using System;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 10f;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    
    public bool IsAlive => currentHealth != 0f;

    public event Action OnDeath;
    public event Action<float> OnDamageTaken;

    private float currentHealth;

    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        OnDamageTaken?.Invoke(damage);
        
        if (currentHealth == 0f)        
            OnDeath?.Invoke();
    }
}
