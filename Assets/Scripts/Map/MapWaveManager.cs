using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    private const int SPAWNER_COUNT = 9;
    private const int COLUMNS_PER_SPAWNER = 5; // Bas, Vol, Tan, Fas, Tot.
    private const int FIRST_DATA_ROW = 4;      // Row index for Wave 1

    [SerializeField] private WaveSpawner[] spawners = new WaveSpawner[SPAWNER_COUNT];
    [SerializeField] private TextAsset waveData;
    [SerializeField] private float delayBetweenEnemies = 0.1f;
    [SerializeField] private float delayBetweenWaves = 10f;

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject basPrefab;
    [SerializeField] private GameObject volPrefab;
    [SerializeField] private GameObject tanPrefab;
    [SerializeField] private GameObject fasPrefab;

    private MapDataLoader dataLoader;
    private int maxNumberOfWaves = 0;

    public void Awake()
    {
        dataLoader = GetComponent<MapDataLoader>();
        if (waveData != null)
            LoadWaveDataIntoSpawners();
    }

    public void Start()
    {
        if (maxNumberOfWaves > 0)
            StartCoroutine(StartAllWaves());
    }

    private void OnValidate()
    {
        if (spawners == null || spawners.Length != SPAWNER_COUNT)
            Array.Resize(ref spawners, SPAWNER_COUNT);
    }

    private void LoadWaveDataIntoSpawners()
    {
        string[] lines = waveData.text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        List<Wave>[] spawnerWaves = new List<Wave>[SPAWNER_COUNT];
        for (int s = 0; s < SPAWNER_COUNT; s++)
        {
            spawnerWaves[s] = new List<Wave>();
        }

        int validWaveCount = 0;

        for (int row = FIRST_DATA_ROW; row < lines.Length; row++)
        {
            string[] cols = lines[row].Split(';');
            if (cols.Length == 0) continue;

            // Stop parsing when reaching the Total footer row
            if (cols[0].Trim().Equals("Total", StringComparison.OrdinalIgnoreCase))
                break;

            // Skip empty wave rows (e.g., waves 16-25 where S1's Total column is empty)
            if (cols.Length <= 5 || string.IsNullOrWhiteSpace(cols[5]))
                continue;

            validWaveCount++;

            for (int s = 0; s < SPAWNER_COUNT; s++)
            {
                int baseCol = 1 + (s * COLUMNS_PER_SPAWNER);
                int basCount = ParseCount(cols, baseCol);
                int volCount = ParseCount(cols, baseCol + 1);
                int tanCount = ParseCount(cols, baseCol + 2);
                int fasCount = ParseCount(cols, baseCol + 3);

                List<GameObject> prefabs = new List<GameObject>();
                AddPrefabs(prefabs, basPrefab, basCount);
                AddPrefabs(prefabs, volPrefab, volCount);
                AddPrefabs(prefabs, tanPrefab, tanCount);
                AddPrefabs(prefabs, fasPrefab, fasCount);

                Wave wave = new Wave { enemiesPrefabs = prefabs.ToArray() };
                spawnerWaves[s].Add(wave);
            }
        }

        maxNumberOfWaves = validWaveCount;

        // Assign parsed waves back to each WaveSpawner
        for (int s = 0; s < SPAWNER_COUNT; s++)
        {
            if (spawners[s] != null)
            {
                spawners[s].waves = spawnerWaves[s].ToArray();
            }
        }
    }

    private int ParseCount(string[] cols, int index)
    {
        if (index >= cols.Length) return 0;
        string val = cols[index].Trim();
        if (string.IsNullOrEmpty(val) || val == "-") return 0;
        return int.TryParse(val, out int result) ? result : 0;
    }

    private void AddPrefabs(List<GameObject> list, GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;
        for (int i = 0; i < count; i++)
            list.Add(prefab);
    }

    private IEnumerator StartAllWaves()
    {
        for (int i = 0; i < maxNumberOfWaves; ++i)
        {
            StartWave(i);
            yield return new WaitForSeconds(delayBetweenWaves);
        }
    }

    public void StartWave(int waveIndex)
    {
        if (waveData == null) return;

        foreach (var spawner in spawners)
        {
            if (spawner == null) continue;
            if (waveIndex < 0 || waveIndex >= spawner.waves.Length) continue;

            // Skip inactive spawners for this wave
            if (spawner.waves[waveIndex].enemiesPrefabs == null || spawner.waves[waveIndex].enemiesPrefabs.Length == 0)
                continue;

            Debug.Log("Starting wave index=" + waveIndex + " on " + spawner.name);
            StartCoroutine(SpawnWaveForSpawner(spawner, spawner.waves[waveIndex]));
        }
    }

    private IEnumerator SpawnWaveForSpawner(WaveSpawner spawner, Wave wave)
    {
        var spawnerFace = spawner.GetClosestFace();

        foreach (GameObject enemyPrefab in wave.enemiesPrefabs)
        {
            var enemy = Instantiate(enemyPrefab, spawner.transform);
            foreach (var component in enemy.GetComponents<IEnemy>())
                component.Init(dataLoader, spawnerFace);

            yield return new WaitForSeconds(delayBetweenEnemies);
        }
    }

    private void ShuffleArray<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}
