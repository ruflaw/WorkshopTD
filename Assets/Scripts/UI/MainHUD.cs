using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private MapCurrencyManager currencyManager;
    [SerializeField] private InputActionReference upgradeAction;

    [Header("Objects")]
    [SerializeField] private TextMeshProUGUI currencyLabel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] internal CanvasGroupFader canvasGroupFader;

    [SerializeField] private List<ShortcutButton> shortcutButtons;

    private MapInput mapInput;
    private MapDataLoader dataLoader;

    public float targetAlpha = 0f;

    public void Awake()
    {
        // ugly ahh dependency but works.
        mapInput = currencyManager.gameObject.GetComponent<MapInput>();
        dataLoader = currencyManager.gameObject.GetComponent<MapDataLoader>();
    }

    private void Start()
    {
        canvasGroup.alpha = 0f;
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
        if (aimedFace == null || aimedFace.Inactive()) return;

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
                    {
                        button.TriggerActivationFlash(false);
                        continue;
                    }
                    
                    cooldownButton.StartCooldown();
                }

                if (aimedFace.typeIndex != (int)FaceType.Placeable &&
                    button.facePlaceable) return;

                // Technically, both Powers & Towers have a cost, but powers cost is set to zero
                var spawnedInstance = Instantiate(button.prefabToSpawn);
                int cost = spawnedInstance.GetComponent<Cost>().cost;
                
                if (cost > currencyManager.Amount || button.facePlaceable && aimedFace.state.occupiedBy != null)
                {
                    button.TriggerActivationFlash(false);
                    Destroy(spawnedInstance);
                    break;
                }


                if (button.facePlaceable)
                {
                    if (!aimedFace.state.wired)
                    {
                        button.TriggerActivationFlash(false);
                        Destroy(spawnedInstance);
                        continue;
                    }

                    button.TriggerActivationFlash(true);
                    currencyManager.Add(-cost);
                    aimedFace.state.occupiedBy = spawnedInstance;
                    MapInput.PlaceObjectOnFaceInstantly(spawnedInstance, aimedFace);
                }
                else
                {
                    
                }
                
                foreach (var component in spawnedInstance.GetComponents<ITower>())
                    component.Initialize(aimedFace, dataLoader);
                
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
                    MapInput.PlaceObjectOnFaceInstantly(upgradedTowerInstance, aimedFace);
                }
            }
        }

        aimedFace.state.RefreshVisual();
    }

    private void UpdateCurrencyLabel(int amount)
    {
        currencyLabel.text = amount.ToString();
    }
}
