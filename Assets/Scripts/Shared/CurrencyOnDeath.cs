using UnityEngine;

[RequireComponent(typeof(Health))]
public class CurrencyOnDeath : MonoBehaviour
{
    [SerializeField] private int amountToDrop = 100;

    private void Start()
    {
        GetComponent<Health>().OnDeath += AddCurrencyOnDeath;
    }

    private void AddCurrencyOnDeath()
    {
        if (MapCurrencyManager.current == null)
            return;
        
        MapCurrencyManager.current.Add(amountToDrop);
    }
}
