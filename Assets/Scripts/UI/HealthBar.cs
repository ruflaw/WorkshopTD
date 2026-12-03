using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private RectTransform healthFillRect;

    private void Start()
    {
        health.HealthChanged += OnHealthChanged;
        OnHealthChanged(health.CurrentHealth);
    }

    public void OnHealthChanged(float _)
    {
        if (healthFillRect == null)
            return;
        
        healthFillRect.localScale = new Vector3(
            health.CurrentHealthPercent,
            healthFillRect.localScale.y,
            healthFillRect.localScale.z
        );
    }
}
