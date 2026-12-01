using System;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    [SerializeField] private WaveSpawner[] spawners;

    public int currentWave = 0;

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

            foreach (var enemyPrefab in wave.enemiesPrefabs)
            {
                var enemy = Instantiate(enemyPrefab);
                enemy.transform.position = spawner.transform.position;
            }
        }
    }
}
