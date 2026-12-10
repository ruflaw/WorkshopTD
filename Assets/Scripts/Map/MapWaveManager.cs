using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    private const int SPAWNER_COUNT = 9;

    [SerializeField] private WaveSpawner[] spawners = new WaveSpawner[SPAWNER_COUNT];
    [SerializeField] private TextAsset waveData;
    
    [Header("Wave Settings")]
    [Tooltip("1-based wave number to start on (e.g., 1 = first wave, 5 = fifth wave).")]
    [Min(1)]
    [SerializeField] private int startingWave = 1;
    [SerializeField] private float delayBetweenEnemies = 0.1f;
    [SerializeField] private float delayBetweenWaves = 10f;

    [Header("Enemy Prefabs (IDs 0 to 3)")]
    [SerializeField] private GameObject basPrefab; // ID 0
    [SerializeField] private GameObject volPrefab; // ID 1
    [SerializeField] private GameObject tanPrefab; // ID 2
    [SerializeField] private GameObject fasPrefab; // ID 3

    [Header("Randomization Settings")]
    [SerializeField] private Vector2 initialSpawnerDelayRange = new Vector2(0f, 1.5f);
    [SerializeField] private Vector2 enemySpawnDelayRange = new Vector2(0.8f, 1.2f);

    private MapDataLoader dataLoader;
    private int maxNumberOfWaves = 0;

    public void Awake()
    {
        dataLoader = GetComponent<MapDataLoader>();
        if (waveData != null)
            LoadWaveDataIntoSpawners();
    }

    // public void Start()
    // {
    //     StartAllWaves();
    // }

    public void StartAllWaves()
    {
        if (maxNumberOfWaves > 0)
            StartCoroutine(StartAllWavesCoroutine());
    }

    private void OnValidate()
    {
        if (spawners == null || spawners.Length != SPAWNER_COUNT)
            Array.Resize(ref spawners, SPAWNER_COUNT);

        // Ensure startingWave never drops below 1 in the Inspector
        if (startingWave < 1)
            startingWave = 1;
    }

    private void LoadWaveDataIntoSpawners()
    {
        string[] lines = waveData.text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        // Locate the header row ("Vague;S1;S2;...") dynamically
        int firstDataRow = -1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].TrimStart().StartsWith("Vague;", StringComparison.OrdinalIgnoreCase))
            {
                firstDataRow = i + 1;
                break;
            }
        }

        if (firstDataRow == -1)
        {
            Debug.LogError("Could not find Vague;S1... header row in waveData CSV.");
            return;
        }

        List<Wave>[] spawnerWaves = new List<Wave>[SPAWNER_COUNT];
        for (int s = 0; s < SPAWNER_COUNT; s++)
        {
            spawnerWaves[s] = new List<Wave>();
        }

        int validWaveCount = 0;

        for (int row = firstDataRow; row < lines.Length; row++)
        {
            string[] cols = lines[row].Split(';');
            if (cols.Length <= 1) continue;

            // Stop if a Total footer row is ever present
            if (cols[0].Trim().Equals("Total", StringComparison.OrdinalIgnoreCase))
                break;

            // Check if at least one spawner (cols 1..9) has sequence data for this wave
            bool hasAnySpawnerData = false;
            for (int s = 0; s < SPAWNER_COUNT; s++)
            {
                int colIndex = s + 1;
                if (colIndex < cols.Length && !string.IsNullOrWhiteSpace(cols[colIndex]))
                {
                    hasAnySpawnerData = true;
                    break;
                }
            }

            // Skip empty wave rows (e.g., Waves 16-25)
            if (!hasAnySpawnerData)
                continue;

            validWaveCount++;

            for (int s = 0; s < SPAWNER_COUNT; s++)
            {
                int colIndex = s + 1; // S1 is col 1, S2 is col 2, ..., S9 is col 9
                string sequence = colIndex < cols.Length ? cols[colIndex].Trim() : string.Empty;
                GameObject[] orderedPrefabs = ParseSequenceToPrefabs(sequence);

                Wave wave = new Wave { enemiesPrefabs = orderedPrefabs };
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

    private GameObject[] ParseSequenceToPrefabs(string sequence)
    {
        if (string.IsNullOrWhiteSpace(sequence))
            return Array.Empty<GameObject>();

        // RemoveEmptyEntries safely ignores trailing dashes (e.g. "0-1-0-")
        string[] tokens = sequence.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
        List<GameObject> prefabs = new List<GameObject>(tokens.Length);

        foreach (string token in tokens)
        {
            if (int.TryParse(token.Trim(), out int enemyId))
            {
                GameObject prefab = GetPrefabById(enemyId);
                if (prefab != null)
                {
                    prefabs.Add(prefab);
                }
                else
                {
                    Debug.LogWarning($"No prefab assigned or unknown enemy ID {enemyId} in sequence '{sequence}'.");
                }
            }
        }

        return prefabs.ToArray();
    }

    private GameObject GetPrefabById(int id)
    {
        return id switch
        {
            0 => basPrefab,
            1 => volPrefab,
            2 => tanPrefab,
            3 => fasPrefab,
            _ => null
        };
    }

    private IEnumerator StartAllWavesCoroutine()
    {
        // Convert 1-based Inspector input to 0-based array index and clamp within valid bounds
        int startIndex = Mathf.Clamp(startingWave - 1, 0, maxNumberOfWaves - 1);

        if (startingWave > maxNumberOfWaves)
        {
            Debug.LogWarning($"Starting wave ({startingWave}) exceeds total loaded waves ({maxNumberOfWaves}). Clamping to wave {maxNumberOfWaves}.");
        }

        for (int i = startIndex; i < maxNumberOfWaves; ++i)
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

            Debug.Log($"Starting wave {waveIndex + 1} (index={waveIndex}) on {spawner.name}");
            StartCoroutine(SpawnWaveForSpawner(spawner, spawner.waves[waveIndex]));
        }
    }

    private IEnumerator SpawnWaveForSpawner(WaveSpawner spawner, Wave wave)
    {
        // 1. Random initial delay so spawners don't all trigger on the exact same frame
        float startDelay = UnityEngine.Random.Range(initialSpawnerDelayRange.x, initialSpawnerDelayRange.y);
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        var spawnerFace = spawner.GetClosestFace();

        foreach (GameObject enemyPrefab in wave.enemiesPrefabs)
        {
            var enemy = Instantiate(enemyPrefab, spawner.transform);
            foreach (var component in enemy.GetComponents<IEnemy>())
                component.Init(dataLoader, spawnerFace);

            // 3. Randomize the interval between individual enemies
            float nextEnemyDelay = delayBetweenEnemies * UnityEngine.Random.Range(enemySpawnDelayRange.x, enemySpawnDelayRange.y);
            yield return new WaitForSeconds(nextEnemyDelay);
        }
    }
}
