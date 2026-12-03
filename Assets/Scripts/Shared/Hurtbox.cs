using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] private Health health;

    public void Damage(float damage)
    {
        health.TakeDamage(damage);
    }
}
