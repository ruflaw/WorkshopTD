using System;
using System.Collections;
using UnityEngine;

public class MapCurrencyManager : MonoBehaviour
{
    [SerializeField] private int defaultCurrencyAmount;
    [SerializeField] private bool infiniteCurrency = false;

    public static MapCurrencyManager current = null;

    private int currentAmount;
    public int Amount
    {
        get
        {
            if (infiniteCurrency)
                return 9_999_999;
            
            return currentAmount;
        }
    }

    public event Action<int> CurrencyChanged;

    private void Start()
    {
        current = this;
        Set(defaultCurrencyAmount);
    }

    private void Set(int amount)
    {
        currentAmount = amount;
        CurrencyChanged?.Invoke(currentAmount);
    }

    public void Add(int amount)
    {
        Set(Mathf.Clamp(currentAmount + amount, 0, 99999));
    }
}
