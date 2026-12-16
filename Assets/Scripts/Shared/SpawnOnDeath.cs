using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(Health))]
public class SpawnOnDeath : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int amount;
    [SerializeField] private float destroyAfterSeconds = -1f;

    private void Start()
    {
        GetComponent<Health>().OnDeath += SpawnOnDeathCallback;
    }

    private void SpawnOnDeathCallback()
    {
        for (int i = 0 ; i < amount; ++i)
        {
            var instance = Instantiate(prefabToSpawn);
            instance.transform.position = transform.position;

            if (instance.TryGetComponent<VisualEffect>(out var ve))
            {
                ve.Play();
            }
            
            if (destroyAfterSeconds != -1f && destroyAfterSeconds > 0f)
                Destroy(instance, destroyAfterSeconds);
        }
    }
}
