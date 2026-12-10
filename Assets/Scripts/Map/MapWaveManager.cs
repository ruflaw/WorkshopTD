using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    private const int SPAWNER_COUNT = 9;

    [SerializeField] private WaveSpawner[] spawners = new WaveSpawner[SPAWNER_COUNT];
    [SerializeField] private TextAsset waveData;
    
    [Header("Wave Settings")]
    [SerializeField] private bool startAllWavesOnStart = false;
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

    public void Start()
    {
        if (startAllWavesOnStart)
            StartAllWaves();
    }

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

        // Locate the header row ("Vague;S1;S2;...") dynamically and detect delimiter
        int firstDataRow = -1;
        char delimiter = ';';

        for (int i = 0; i < lines.Length; i++)
        {
            string trimmed = lines[i].TrimStart();
            if (trimmed.StartsWith("Vague;", StringComparison.OrdinalIgnoreCase))
            {
                delimiter = ';';
                firstDataRow = i + 1;
                break;
            }
            if (trimmed.StartsWith("Vague,", StringComparison.OrdinalIgnoreCase))
            {
                delimiter = ',';
                firstDataRow = i + 1;
                break;
            }
            if (trimmed.StartsWith("Vague\t", StringComparison.OrdinalIgnoreCase))
            {
                delimiter = '\t';
                firstDataRow = i + 1;
                break;
            }
        }

        if (firstDataRow == -1)
        {
            Debug.LogError("Could not find 'Vague;S1...' header row in waveData CSV.");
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
            string[] cols = lines[row].Split(delimiter);
            if (cols.Length <= 1) continue;

            // Stop if a Total footer row is ever present
            if (cols[0].Trim().Equals("Total", StringComparison.OrdinalIgnoreCase)) break;

            // Check if at least one spawner (cols 1..9) has sequence data for this wave
            // Note: Cols 10..18 are "Contrôle" ("OK") and Cols 19..27 are "Suggestion groupée", which are ignored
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
            if (!hasAnySpawnerData) continue;

            validWaveCount++;

            for (int s = 0; s < SPAWNER_COUNT; s++)
            {
                int colIndex = s + 1; // S1 is col 1, S2 is col 2, ..., S9 is col 9
                string sequence = colIndex < cols.Length ? cols[colIndex].Trim() : string.Empty;

                ParseSequenceToWaveData(sequence, out GameObject[] orderedPrefabs, out float[] spawnDelays);

                Wave wave = new Wave
                {
                    enemiesPrefabs = orderedPrefabs,
                    spawnDelays = spawnDelays // <-- Update this field name if your Wave class uses a different name
                };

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

    private void ParseSequenceToWaveData(string sequence, out GameObject[] prefabs, out float[] delays)
    {
        if (string.IsNullOrWhiteSpace(sequence))
        {
            prefabs = Array.Empty<GameObject>();
            delays = Array.Empty<float>();
            return;
        }

        // Split entries by '|' (RemoveEmptyEntries safely ignores the trailing '|')
        string[] entries = sequence.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

        List<GameObject> prefabList = new List<GameObject>(entries.Length);
        List<float> delayList = new List<float>(entries.Length);

        foreach (string entry in entries)
        {
            string trimmedEntry = entry.Trim();
            if (string.IsNullOrEmpty(trimmedEntry)) continue;

            // Expected format: "ID-délai" (e.g., "0-1" or "3-0.5")
            string[] parts = trimmedEntry.Split('-');

            if (int.TryParse(parts[0].Trim(), out int enemyId))
            {
                GameObject prefab = GetPrefabById(enemyId);
                if (prefab != null)
                {
                    float delay = 0f;
                    if (parts.Length > 1)
                    {
                        // Normalize comma to dot just in case, then parse with InvariantCulture
                        string delayStr = parts[1].Trim().Replace(',', '.');
                        if (!float.TryParse(delayStr, NumberStyles.Float, CultureInfo.InvariantCulture, out delay))
                        {
                            Debug.LogWarning($"Invalid delay '{parts[1]}' in entry '{trimmedEntry}' (sequence: '{sequence}'). Defaulting to 0s.");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Missing delay in entry '{trimmedEntry}' (sequence: '{sequence}'). Defaulting to 0s.");
                    }

                    prefabList.Add(prefab);
                    delayList.Add(delay);
                }
                else
                {
                    Debug.LogWarning($"No prefab assigned or unknown enemy ID {enemyId} in sequence '{sequence}'.");
                }
            }
            else
            {
                Debug.LogWarning($"Invalid enemy ID '{parts[0]}' in entry '{trimmedEntry}' (sequence: '{sequence}').");
            }
        }

        prefabs = prefabList.ToArray();
        delays = delayList.ToArray();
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
