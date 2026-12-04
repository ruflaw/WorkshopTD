using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private MapCurrencyManager currencyManager;
    [SerializeField] private GameObject towerButtonsContainer;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI currencyLabel;

    private MapInput mapInput;

    public void Awake()
    {
        // ugly ahh dependency but works.
        mapInput = currencyManager.gameObject.GetComponent<MapInput>();
    }

    public void Start()
    {
        UpdateCurrencyLabel(currencyManager.Amount);

        foreach (var towerButton in GetComponentsInChildren<TowerButton>())
        {
            towerButton.GetComponent<Button>().onClick.AddListener(
                () => OnButtonClick(towerButton));
        }
    }

    public void OnEnable()
    {
        currencyManager.CurrencyChanged += UpdateCurrencyLabel;
    }

    public void OnDisable()
    {
        currencyManager.CurrencyChanged -= UpdateCurrencyLabel;
    }

    private void UpdateCurrencyLabel(int amount)
    {
        currencyLabel.text = amount.ToString();
    }

    private void OnButtonClick(TowerButton button)
    {
        // if (button == null || button.towerPrefab == null) return;
        
        // if (!button.towerPrefab.TryGetComponent<Tower>(out _))
        // {
        //     Debug.LogError("The assigned prefab of the TowerButton pressed doesn't have the Tower component.");
        //     return;
        // }

        // int towerCost = button.towerPrefab.GetComponent<TowerCost>().cost;

        // if (currencyManager.Amount < towerCost)
        // {
        //     Debug.Log("Not enough currency to buy tower!");
        //     // TODO: Handle not enough currency to buy tower.
        //     return;
        // }

        // var state = mapInput.stateMachine.GetState<MapPlacementState>();
        // if (mapInput.stateMachine.CurrentState is MapPlacementState)
        // {
        //     if (state.prefabToPlace == button.towerPrefab)
        //     {
        //         mapInput.stateMachine.ChangeState<MapDefaultState>();
        //         return;
        //     }
        // }

        // state.prefabToPlace = button.towerPrefab;
        // mapInput.stateMachine.ChangeState<MapPlacementState>(true);
    }
}
