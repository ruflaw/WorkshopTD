using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShortcutButton : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public InputActionReference spawnAction;
    public bool facePlaceable = true;

    [SerializeField] private TextMeshProUGUI shortcutText;

    private void Start()
    {
        shortcutText.richText = true;
        UpdateShortcutButtonLabel();
    }

    private void Update()
    {
        UpdateShortcutButtonLabel();
    }

    private void UpdateShortcutButtonLabel()
    {
        if (spawnAction != null && spawnAction.action != null)
        {
            string buttonName = spawnAction.action.GetBindingDisplayString();
            string prefabName = "";
            
            if (prefabToSpawn != null)
            {
                var cost = prefabToSpawn.GetComponent<Cost>().cost;

                if (cost != 0f)
                    prefabName += cost.ToString() + " <sprite=0>";
            }
            
            if (TryGetComponent<CooldownButton>(out var cooldownButton))
            {
                var current = cooldownButton.CurrentCooldownTimer;
                if (current <= 0f)
                {
                    prefabName += "Available";
                }
                else
                {
                    prefabName += cooldownButton.CurrentCooldownTimer.ToString("F3") + " s";
                }
            }

            shortcutText.text = prefabName + "\n(" + buttonName + ")";
        }
    }
}
