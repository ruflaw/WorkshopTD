using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    private const int SPAWNER_COUNT = 9;

    /// <summary>Fired when a wave has finished spawning AND all its enemies have been destroyed. Passes the 1-based wave number.</summary>
    public event Action<int> OnWaveCleared;

    /// <summary>Fired when the final wave is cleared and no enemies remain.</summary>
    public event Action OnAllWavesCleared;

    [SerializeField] private WaveSpawner[] spawners = new WaveSpawner[SPAWNER_COUNT];
    public Transform FirstSpawner => spawners[0]?.transform;

    [SerializeField] private TextMeshProUGUI waveCountLabel;

    [SerializeField] private float healthMultiplicatorPerWave = 1.2f;

    [Tooltip("CSV de l'onglet « Ordre de spawn » : export complet de l'onglet OU spawn_order.csv (en-tête wave,S1..S9). L'en-tête est détecté automatiquement.")]
    [SerializeField] private TextAsset waveData;

    [Header("Wave Settings")]
    [SerializeField] private bool startAllWavesOnStart = false;

    [Min(1)]
    [SerializeField] private int startingWave = 1;

    [SerializeField] private float delayBetweenWaves = 10f;

    [Tooltip("Attendre que tous les spawners aient fini d'envoyer leurs ennemis avant de compter delayBetweenWaves.")]
    [SerializeField] private bool waitForSpawnEnd = true;

    [Header("Enemy Prefabs (IDs 0 to 3)")]
    [SerializeField] private GameObject basPrefab; // ID 0
    [SerializeField] private GameObject volPrefab; // ID 1
    [SerializeField] private GameObject tanPrefab; // ID 2
    [SerializeField] private GameObject fasPrefab; // ID 3

    private MapDataLoader dataLoader;
    private int maxNumberOfWaves = 0;
    private int runningSpawns = 0;
    private float currentHealthMultiplicator = 1f;

    // --- WAVE TRACKING STATE ---
    private readonly Dictionary<int, int> remainingEnemiesPerWave = new Dictionary<int, int>();
    private readonly Dictionary<int, int> activeSpawnersPerWave = new Dictionary<int, int>();
    private readonly HashSet<int> clearedWaves = new HashSet<int>();
    private bool allWavesStarted = false;
    private bool allWavesEventFired = false;

    public int WaveCount => maxNumberOfWaves;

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
        {
            allWavesStarted = false;
            allWavesEventFired = false;
            clearedWaves.Clear();
            StartCoroutine(StartAllWavesCoroutine());
        }
    }

    private void OnValidate()
    {
        if (spawners == null || spawners.Length != SPAWNER_COUNT)
            Array.Resize(ref spawners, SPAWNER_COUNT);

        if (startingWave < 1)
            startingWave = 1;
    }

    private void LoadWaveDataIntoSpawners()
    {
        string[] lines = waveData.text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

        int headerRow = -1;
        char delimiter = ',';
        for (int row = 0; row < lines.Length; row++)
        {
            char d = DetectDelimiter(lines[row]);
            string[] cols = SplitLine(lines[row], d);
            if (cols.Length > SPAWNER_COUNT && IsWaveHeader(cols[0]) && cols[1].Trim().Equals("S1", StringComparison.OrdinalIgnoreCase))
            {
                headerRow = row;
                delimiter = d;
                break;
            }
        }

        if (headerRow < 0)
        {
            Debug.LogError("waveData : en-tête introuvable (une ligne qui commence par « Vague » ou « wave » suivie de S1…S9).");
            return;
        }

        var sequences = new Dictionary<int, string[]>();
        int highestWave = 0;

        for (int row = headerRow + 1; row < lines.Length; row++)
        {
            if (string.IsNullOrWhiteSpace(lines[row]))
                continue;

            string[] cols = SplitLine(lines[row], delimiter);
            if (cols.Length < 2)
                continue;

            string first = cols[0].Trim();
            if (first.Equals("Total", StringComparison.OrdinalIgnoreCase))
                break;
            if (!int.TryParse(first, NumberStyles.Integer, CultureInfo.InvariantCulture, out int waveNumber) || waveNumber < 1)
                continue;

            string[] perSpawner = new string[SPAWNER_COUNT];
            bool hasData = false;
            for (int s = 0; s < SPAWNER_COUNT; s++)
            {
                int c = 1 + s;
                perSpawner[s] = c < cols.Length ? cols[c].Trim() : string.Empty;
                if (perSpawner[s].Length > 0) hasData = true;
            }

            if (!hasData)
                continue;

            sequences[waveNumber] = perSpawner;
            highestWave = Mathf.Max(highestWave, waveNumber);
        }

        maxNumberOfWaves = highestWave;

        for (int s = 0; s < SPAWNER_COUNT; s++)
        {
            if (spawners[s] == null)
                continue;

            Wave[] waves = new Wave[highestWave];
            for (int w = 1; w <= highestWave; w++)
            {
                string seq = sequences.TryGetValue(w, out string[] row) ? row[s] : string.Empty;
                ParseSequenceToWaveData(seq, out GameObject[] prefabs, out float[] delays);
                waves[w - 1] = new Wave { enemiesPrefabs = prefabs, spawnDelays = delays };
            }
            spawners[s].waves = waves;
        }

        Debug.Log($"MapWaveManager : {highestWave} vagues chargées ({sequences.Count} avec des ennemis).");
    }

    private static bool IsWaveHeader(string cell)
    {
        string c = cell.Trim().Trim('"');
        return c.Equals("Vague", StringComparison.OrdinalIgnoreCase) || c.Equals("wave", StringComparison.OrdinalIgnoreCase);
    }

    private static char DetectDelimiter(string line)
    {
        if (line.Contains("\t")) return '\t';
        if (line.Contains(";")) return ';';
        return ',';
    }

    private static string[] SplitLine(string line, char delimiter)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
                else inQuotes = !inQuotes;
            }
            else if (ch == delimiter && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }
        result.Add(current.ToString());
        return result.ToArray();
    }

    private void ParseSequenceToWaveData(string sequence, out GameObject[] prefabs, out float[] delays)
    {
        if (string.IsNullOrWhiteSpace(sequence))
        {
            prefabs = Array.Empty<GameObject>();
            delays = Array.Empty<float>();
            return;
        }

        string[] entries = sequence.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
        var prefabList = new List<GameObject>(entries.Length);
        var delayList = new List<float>(entries.Length);

        foreach (string entry in entries)
        {
            string trimmedEntry = entry.Trim();
            if (trimmedEntry.Length == 0)
                continue;

            string[] parts = trimmedEntry.Split('-');
            if (!int.TryParse(parts[0].Trim(), out int enemyId))
            {
                Debug.LogWarning($"Invalid enemy ID '{parts[0]}' in entry '{trimmedEntry}' (sequence: '{sequence}').");
                continue;
            }

            GameObject prefab = GetPrefabById(enemyId);
            if (prefab == null)
            {
                Debug.LogWarning($"No prefab assigned or unknown enemy ID {enemyId} in sequence '{sequence}'.");
                continue;
            }

            float delay = 0f;
            if (parts.Length > 1)
            {
                string delayStr = parts[1].Trim().Replace(',', '.');
                if (!float.TryParse(delayStr, NumberStyles.Float, CultureInfo.InvariantCulture, out delay) || delay < 0f)
                {
                    Debug.LogWarning($"Invalid delay '{parts[1]}' in entry '{trimmedEntry}' (sequence: '{sequence}'). Defaulting to 0s.");
                    delay = 0f;
                }
            }
            else
            {
                Debug.LogWarning($"Missing delay in entry '{trimmedEntry}' (sequence: '{sequence}'). Defaulting to 0s.");
            }

            prefabList.Add(prefab);
            delayList.Add(delay);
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
        int startIndex = Mathf.Clamp(startingWave - 1, 0, maxNumberOfWaves - 1);

        if (startingWave > maxNumberOfWaves)
            Debug.LogWarning($"Starting wave ({startingWave}) exceeds total loaded waves ({maxNumberOfWaves}). Clamping to wave {maxNumberOfWaves}.");

        for (int i = startIndex; i < maxNumberOfWaves; ++i)
        {
            StartWave(i, currentHealthMultiplicator);
            currentHealthMultiplicator *= healthMultiplicatorPerWave;

            if (waitForSpawnEnd)
            {
                while (runningSpawns > 0)
                    yield return null;
            }

            if (i < maxNumberOfWaves - 1)
                yield return new WaitForSeconds(delayBetweenWaves);
        }

        allWavesStarted = true;
        CheckAllWavesCleared();
    }


    public void StartWave(int waveIndex, float healthMultiplicator)
    {
        if (waveData == null)
            return;
        int waveNumber = waveIndex + 1;

        waveCountLabel.text = "Wave #" + waveNumber.ToString();

        remainingEnemiesPerWave.TryAdd(waveNumber, 0);
        activeSpawnersPerWave.TryAdd(waveNumber, 0);
        bool anySpawnerActive = false;
        foreach (var spawner in spawners)
        {
            if (spawner == null || spawner.waves == null)
                continue;
            if (waveIndex < 0 || waveIndex >= spawner.waves.Length)
                continue;
            Wave wave = spawner.waves[waveIndex];
            if (wave.enemiesPrefabs == null || wave.enemiesPrefabs.Length == 0)
                continue;
            anySpawnerActive = true;
            Debug.Log($"Starting wave {waveNumber} (index={waveIndex}) on {spawner.name}");
            StartCoroutine(SpawnWaveForSpawner(spawner, wave, waveNumber, healthMultiplicator));
        }
        // If a wave row was completely empty, mark it cleared immediately
        if (!anySpawnerActive)
            TryCompleteWave(waveNumber);
    }
    private IEnumerator SpawnWaveForSpawner(WaveSpawner spawner, Wave wave, int waveNumber, float healthMultiplicator)
    {
        runningSpawns++;
        activeSpawnersPerWave[waveNumber]++;
        var spawnerFace = spawner.GetClosestFace();
        for (int i = 0; i < wave.enemiesPrefabs.Length; i++)
        {
            float delay = (wave.spawnDelays != null && i < wave.spawnDelays.Length) ? wave.spawnDelays[i] : 0f;
            GameObject enemyPrefab = wave.enemiesPrefabs[i];
            if (enemyPrefab != null)
            {
                remainingEnemiesPerWave[waveNumber]++;
                var enemy = Instantiate(enemyPrefab, spawner.transform);
                foreach (var component in enemy.GetComponents<IEnemy>())
                    component.Init(dataLoader, spawnerFace);
                
                if (enemy.TryGetComponent<Health>(out var health))
                {
                    health.maxHealth *= healthMultiplicator;
                    health.currentHealth = health.maxHealth;
                }

                // Attach tracker to detect when this enemy is destroyed/killed
                var tracker = enemy.AddComponent<WaveEnemyTracker>();
                tracker.Init(this, waveNumber);
            }
            yield return new WaitForSeconds(delay);
        }
        runningSpawns--;
        activeSpawnersPerWave[waveNumber]--;
        TryCompleteWave(waveNumber);
    }
    internal void NotifyEnemyKilled(int waveNumber)
    {
        if (remainingEnemiesPerWave.ContainsKey(waveNumber))
        {
            remainingEnemiesPerWave[waveNumber] = Mathf.Max(0, remainingEnemiesPerWave[waveNumber] - 1);
            TryCompleteWave(waveNumber);
        }
    }
    private void TryCompleteWave(int waveNumber)
    {
        if (clearedWaves.Contains(waveNumber))
            return;
        bool spawnersDone = !activeSpawnersPerWave.TryGetValue(waveNumber, out int spawnersLeft) || spawnersLeft <= 0;
        bool enemiesDone = !remainingEnemiesPerWave.TryGetValue(waveNumber, out int enemiesLeft) || enemiesLeft <= 0;
        if (spawnersDone && enemiesDone)
        {
            clearedWaves.Add(waveNumber);
            OnWaveCleared?.Invoke(waveNumber);
            CheckAllWavesCleared();
        }
    }
    private void CheckAllWavesCleared()
    {
        if (allWavesEventFired || !allWavesStarted)
            return;
        // Ensure every wave from startingWave to maxNumberOfWaves has been cleared
        int firstWave = Mathf.Clamp(startingWave, 1, maxNumberOfWaves);
        for (int w = firstWave; w <= maxNumberOfWaves; w++)
        {
            if (!clearedWaves.Contains(w))
                return;
        }
        allWavesEventFired = true;
        OnAllWavesCleared?.Invoke();
    }
    
    /// Helper component added at runtime to notify MapWaveManager when an enemy is destroyed.
    private class WaveEnemyTracker : MonoBehaviour
    {
        private MapWaveManager manager;
        private int waveNumber;
        public void Init(MapWaveManager waveManager, int wave)
        {
            manager = waveManager;
            waveNumber = wave;
        }
        private void OnDestroy()
        {
            if (manager != null)
                manager.NotifyEnemyKilled(waveNumber);
        }
    }
}
