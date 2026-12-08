using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private MapCurrencyManager currencyManager;

    [Header("Labels")]
    [SerializeField] private TextMeshProUGUI currencyLabel;

    [SerializeField] private List<ShortcutButton> shortcutButtons;

    private MapInput mapInput;
    private MapDataLoader dataLoader;

    public void Awake()
    {
        // ugly ahh dependency but works.
        mapInput = currencyManager.gameObject.GetComponent<MapInput>();
        dataLoader = currencyManager.gameObject.GetComponent<MapDataLoader>();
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

                if (button.facePlaceable)
                {
                    if (!aimedFace.state.wired)
                    {
                        Destroy(spawnedInstance);
                        continue;
                    }

                    // ------ 3X3 Expansion
                    //if (spawnedInstance.TryGetComponent<ExpansionTower>(out _))
                    //{
                    //    foreach (FaceDirection direction in System.Enum.GetValues(typeof(FaceDirection)))
                    //    {
                    //        int neighborId = aimedFace.GetNeighbor(direction);

                    //        if (neighborId == -1)
                    //            continue;

                    //        if (dataLoader.FacesById.TryGetValue(neighborId, out FaceData neighbor))
                    //        {
                    //            neighbor.state.wired = true;
                    //        }
                    //    }
                    //}

                    // ------ 5X5 Expansion
                    if (spawnedInstance.TryGetComponent<ExpansionTower>(out _))
                    {
                        foreach (FaceDirection direction in System.Enum.GetValues(typeof(FaceDirection)))
                        {
                            int neighborId = aimedFace.GetNeighbor(direction);

                            if (!dataLoader.FacesById.TryGetValue(neighborId, out FaceData neighbor))
                                continue;

                            neighbor.state.wired = true;

                            foreach (FaceDirection subDirection in System.Enum.GetValues(typeof(FaceDirection)))
                            {
                                int subNeighborId = neighbor.GetNeighbor(subDirection);

                                if (dataLoader.FacesById.TryGetValue(subNeighborId, out FaceData subNeighbor))
                                {
                                    subNeighbor.state.wired = true;
                                }
                            }
                        }

                        aimedFace.state.wired = true;
                    }

                    currencyManager.Add(-cost);
                    aimedFace.state.occupiedBy = spawnedInstance;
                    aimedFace.state.RefreshVisual();
                    mapInput.PlaceObjectOnFaceInstantly(spawnedInstance, aimedFace);
                }
                else
                {
                    //currencyManager.Add(-cost);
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
