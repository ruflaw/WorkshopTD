using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class MapWaveManager : MonoBehaviour
{
    private const int SPAWNER_COUNT = 9;

    [SerializeField] private WaveSpawner[] spawners = new WaveSpawner[SPAWNER_COUNT];
    public Transform FirstSpawner => spawners[0]?.transform;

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
            StartCoroutine(StartAllWavesCoroutine());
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

        // 1. Find the header row ("Vague;S1;S2…" in the full-sheet export, "wave,S1,S2…" in spawn_order.csv)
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

        // 2. Read wave rows. The wave number comes from column 0, so an empty wave in the middle
        //    keeps its place instead of shifting all the following waves.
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
                continue; // notes or other text below the table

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

        // 3. Build one Wave per wave number for each spawner (empty Wave = inactive spawner)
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
        if (line.Contains(";")) return ';';   // Excel FR « CSV (séparateur : point-virgule) »
        return ',';                           // CSV UTF-8 / spawn_order.csv
    }

    // Splits one CSV line, keeping "quoted;fields" together and removing the quotes.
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

        // Format : ID-délai| (ex. 0-1|0-1|1-0.5|). The trailing | gives an empty entry, ignored.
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
            StartWave(i);

            if (waitForSpawnEnd)
            {
                // Wait until every spawner has sent its last enemy
                while (runningSpawns > 0)
                    yield return null;
            }

            yield return new WaitForSeconds(delayBetweenWaves);
        }
    }

    public void StartWave(int waveIndex)
    {
        if (waveData == null)
            return;

        foreach (var spawner in spawners)
        {
            if (spawner == null || spawner.waves == null)
                continue;

            if (waveIndex < 0 || waveIndex >= spawner.waves.Length)
                continue;

            Wave wave = spawner.waves[waveIndex];
            if (wave.enemiesPrefabs == null || wave.enemiesPrefabs.Length == 0)
                continue; // spawner inactive on this wave

            Debug.Log($"Starting wave {waveIndex + 1} (index={waveIndex}) on {spawner.name}");
            StartCoroutine(SpawnWaveForSpawner(spawner, wave));
        }
    }

    private IEnumerator SpawnWaveForSpawner(WaveSpawner spawner, Wave wave)
    {
        runningSpawns++;
        var spawnerFace = spawner.GetClosestFace();

        for (int i = 0; i < wave.enemiesPrefabs.Length; i++)
        {
            float delay = (wave.spawnDelays != null && i < wave.spawnDelays.Length) ? wave.spawnDelays[i] : 0f;

            GameObject enemyPrefab = wave.enemiesPrefabs[i];
            if (enemyPrefab != null)
            {
                var enemy = Instantiate(enemyPrefab, spawner.transform);
                foreach (var component in enemy.GetComponents<IEnemy>())
                    component.Init(dataLoader, spawnerFace);
            }

            yield return new WaitForSeconds(delay);
        }

        runningSpawns--;
    }
}
