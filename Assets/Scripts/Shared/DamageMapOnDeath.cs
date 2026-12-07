using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageMapOnDeath : MonoBehaviour
{
    [SerializeField] private int damage = 5;

    private Health _health;
    private Health _mapHealth;

    private void Reset()
    {
        enabled = false;
    }

    private void Awake()
    {
        _health = GetComponent<Health>();
        _mapHealth = GameObject.FindWithTag("Map").GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.OnDeath += DamageMapOnDeathCallback;
    }

    private void OnDisable()
    {
        _health.OnDeath -= DamageMapOnDeathCallback;
    }

    private void DamageMapOnDeathCallback()
    {
        _mapHealth.TakeDamage(damage);
    }
}
