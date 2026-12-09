using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private MapCurrencyManager currencyManager;
    [SerializeField] private InputActionReference upgradeAction;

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

        // Placement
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
                // Handle CooldownButtons not run any logic at all.
                if (button.TryGetComponent<CooldownButton>(out var cooldownButton))
                {
                    if (cooldownButton.CooldownStarted && !cooldownButton.CooldownFinished)
                        continue;
                    
                    cooldownButton.StartCooldown();
                }

                if (aimedFace.typeIndex != (int)FaceType.Placeable &&
                    button.facePlaceable) return;

                // Technically, both Powers & Towers have a cost, but powers cost is set to zero
                var spawnedInstance = Instantiate(button.prefabToSpawn);
                int cost = spawnedInstance.GetComponent<Cost>().cost;
                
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

                    // -------------- EXPANSION IS HARDCODED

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
                    
                }
                break;
            }
        }

        // Upgrade Validation
        if (upgradeAction.action.WasPressedThisFrame())
        {
            if (aimedFace.state.occupiedBy != null)
            {
                GameObject tower = aimedFace.state.occupiedBy;
                if (tower.TryGetComponent<TowerUpgrade>(out var towerUpgrade))
                {
                    var cost = towerUpgrade.upgradedPrefab.GetComponent<Cost>().cost;
                    if (cost > currencyManager.Amount)
                        return;
                    
                    currencyManager.Add(-cost);
                    Destroy(tower);
                    var upgradedTowerInstance = Instantiate(towerUpgrade.upgradedPrefab);

                    aimedFace.state.occupiedBy = upgradedTowerInstance;
                    mapInput.PlaceObjectOnFaceInstantly(upgradedTowerInstance, aimedFace);
                }
            }
        }
    }

    private void UpdateCurrencyLabel(int amount)
    {
        currencyLabel.text = amount.ToString();
    }
}
