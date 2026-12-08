using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private MapCurrencyManager currencyManager;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI currencyLabel;

    private MapInput mapInput;
    [SerializeField ]private List<ShortcutButton> shortcutButtons;

    public void Awake()
    {
        // ugly ahh dependency but works.
        mapInput = currencyManager.gameObject.GetComponent<MapInput>();
    }

    private void Start()
    {
        UpdateCurrencyLabel(currencyManager.Amount);
    }

    public void OnEnable()
    {
        currencyManager.CurrencyChanged += UpdateCurrencyLabel;
    }

    public void OnDisable()
    {
        currencyManager.CurrencyChanged -= UpdateCurrencyLabel;
    }

    private void Update()
    {
        FaceData aimedFace = mapInput.CurrentAimedFace;
        if (aimedFace == null) return;
        if (aimedFace.typeIndex != (int)FaceType.Placeable) return;

        foreach (var button in shortcutButtons)
        {
            if (!button.enabled)
                continue;

            if (button.prefabToSpawn == null)
            {
                Debug.LogWarning("ShortcutButton doesn't have a prefab to spawn assigned.");
                continue;
            }

            if (button.spawnAction.action.WasPressedThisFrame())
            {
                var spawnedInstance = Instantiate(button.prefabToSpawn);
                int cost = spawnedInstance.GetComponent<TowerCost>().cost;
                
                if (cost > currencyManager.Amount || button.facePlaceable && aimedFace.state.occupiedBy != null)
                {
                    Destroy(spawnedInstance);
                    break;
                }

                currencyManager.Add(-cost);
                if (button.facePlaceable)
                {
                    if (!aimedFace.state.wired)
                    {
                        Destroy(spawnedInstance);
                        continue;
                    }

                    aimedFace.state.occupiedBy = spawnedInstance;
                    mapInput.PlaceObjectOnFaceInstantly(spawnedInstance, aimedFace);
                }
                else
                {
                    
                }
                break;
            }
        }
    }

    private void UpdateCurrencyLabel(int amount)
    {
        currencyLabel.text = amount.ToString();
    }

    private void OnButtonClick(int button)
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
