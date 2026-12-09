using UnityEngine;

public class FastenerPower : MonoBehaviour
{
    [SerializeField] private float duration = 15f;
    [SerializeField, Min(1.0f)] private float factorWhenActivated = 1.5f;

    static FastenerPower current;
    public static float CurrentFactor = 1f;

    private void Start()
    {
        // Safety for having multiple powers at the same time and keeping only the longest one
        if (current != null)
            Destroy(current.gameObject);
        
        current = this;
        CurrentFactor = factorWhenActivated;
        print("FASTENER ENABLED!!!!!!!!");
        Destroy(this.gameObject, duration);
    }

    private void OnDestroy()
    {
        CurrentFactor = 1f;
        print("FASTENER DISABLED!!!!!!!!");
    }
}
