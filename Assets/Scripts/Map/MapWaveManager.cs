using System;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    [SerializeField] private WaveSpawner[] spawners;

    private MapDataLoader dataLoader;

    private int currentWave = -1;

    public void Awake()
    {
        dataLoader = GetComponent<MapDataLoader>();
    }

    public void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        ++currentWave;
        foreach (var spawner in spawners)
        {
            if (currentWave < 0 || currentWave >= spawner.waves.Length)
            {
                Debug.LogError("Cannot spawn a wave with an out of bounds index.");
                continue;
            }

            Wave wave = spawner.waves[currentWave];
            var spawnerFace = spawner.GetClosestFace();

            foreach (var enemyPrefab in wave.enemiesPrefabs)
            {
                var enemy = Instantiate(enemyPrefab);
                foreach (var component in enemy.GetComponents<IEnemy>())
                    component.Init(dataLoader, spawnerFace);         
            }
        }
    }
}
