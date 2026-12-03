using UnityEngine;

[RequireComponent(typeof(Health))]
public class DestroyOnDeath : MonoBehaviour
{
    private void Start()
    {
        var health = GetComponent<Health>();
        health.OnDeath += OnDeathCallback;
    }

    private void OnDeathCallback()
    {
        Destroy(this.gameObject);
    }
}
