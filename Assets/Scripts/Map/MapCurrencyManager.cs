using System;
using System.Collections;
using UnityEngine;

public class MapCurrencyManager : MonoBehaviour
{
    [SerializeField] private int defaultCurrencyAmount;

    private int currentAmount;
    public int Amount => currentAmount;

    public event Action<int> CurrencyChanged;

    private void Start()
    {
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
