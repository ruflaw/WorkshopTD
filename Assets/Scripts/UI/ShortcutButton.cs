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
            shortcutText.text = buttonName;
        }
    }
}
