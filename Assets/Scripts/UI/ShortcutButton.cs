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
        if (spawnAction != null && spawnAction.action != null)
        {
            string buttonName = spawnAction.action.GetBindingDisplayString();
            string prefabName = "";
            #if UNITY_EDITOR
            if (prefabToSpawn != null)
            {
                var cost = prefabToSpawn.GetComponent<TowerCost>().cost;
                prefabName = prefabToSpawn.name + " " + cost + "$ ";
            }
            #endif

            shortcutText.text = prefabName + "(" + buttonName + ")";
        }
    }
}
