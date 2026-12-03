using UnityEngine;

[RequireComponent(typeof(Health))]
public class SpawnOnDeath : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int amount;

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
        }
    }
}
