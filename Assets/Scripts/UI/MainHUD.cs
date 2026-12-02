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
        currencyLabel.text = "Currency: " + amount;
    }

    private void OnButtonClick(TowerButton button)
    {
        var state = mapInput.stateMachine.GetState<MapPlacementState>();
        state.prefabToPlace = button.towerPrefab;        
        mapInput.stateMachine.ChangeState<MapPlacementState>();
    }
}
