using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public enum FaceDirection
{
    N,
    NE,
    E,
    SE,
    S,
    SW,
    W,
    NW
}

#region JSON Data Models
[System.Serializable]
public class FaceNeighbors
{
    public int N = -1;
    public int NE = -1;
    public int E = -1;
    public int SE = -1;
    public int S = -1;
    public int SW = -1;
    public int W = -1;
    public int NW = -1;
}

[System.Serializable]
public class MapData
{
    public string meshName;
    public int faceCount;
    public List<FaceData> faces;
}

[System.Serializable]
public class FaceData
{
    public int faceId;
    public int typeIndex;
    public Vector3 center;
    public Vector3 normal;
    public Vector2 size;
    public FaceNeighbors neighbors;
    public List<int> topologicalNeighbors;
    public FaceState state;

    public int GetNeighbor(FaceDirection direction)
    {
        if (neighbors == null)
            return -1;

        return direction switch
        {
            FaceDirection.N  => neighbors.N,
            FaceDirection.NE => neighbors.NE,
            FaceDirection.E  => neighbors.E,
            FaceDirection.SE => neighbors.SE,
            FaceDirection.S  => neighbors.S,
            FaceDirection.SW => neighbors.SW,
            FaceDirection.W  => neighbors.W,
            FaceDirection.NW => neighbors.NW,
            _ => -1
        };
    }

    public bool NonPlaceable() => typeIndex != (int)FaceType.Placeable;
    public bool Inactive() => !state.active;
}

[System.Serializable]
public class FaceState
{
    private bool _active = false;
    public bool active
    {
        get => _active;
        set
        {
            _active = value;
            if (_visualInstance != null)
            {
                _visualInstance.SetAllVFXVisible(value);
                RefreshVisual();
            }
        }
    }
    
    public GameObject occupiedBy = null;

    private bool _wired = false;

    private MapFaceVisual _visualInstance;

    public MapFaceVisual VisualInstance
    {
        get => _visualInstance;
        set
        {
            _visualInstance = value;
            RefreshVisual();
        }
    }

    private EnemyIndicator _enemyIndicatorInstance;
    public EnemyIndicator EnemyIndicatorInstance
    {
        get => _enemyIndicatorInstance;
        set
        {
            _enemyIndicatorInstance = value;
        }
    }
    

    public bool wired
    {
        get => _wired;
        set
        {   
            if (_wired == value)
                return;

            _wired = value;
            RefreshVisual();
        }
    }

    public void RefreshVisual()
    {
        if (_visualInstance != null)
        {
            _visualInstance.SetWired(_wired, occupiedBy);
        }
    }
}

public enum FaceType : int
{
    Placeable = 0,
    Walkable = 1,
    EnemySpawnPoint = 2,
    NotAvailable = 3,
    BaseAccess = 4,
}
#endregion

[ExecuteAlways]
public class MapDataLoader : MonoBehaviour
{
    [Header("Assign Blender Exported JSON")]
    [SerializeField] private TextAsset mapJsonFile;

    [Header("Initial Wiring")]
    [SerializeField, Min(0)] private int initialWiredRows = 3;
    [SerializeField, Min(0.0001f)] private float rowTolerance = 0.01f;

    [Header("Editor Debug")]
    [SerializeField] private bool facesStartActive = false;
    [SerializeField] private bool showDebugNodes = true;
    [SerializeField] private bool allowInPrefabIsolationMode = false;

    [Header("Face Visuals")]
    [SerializeField] private GameObject faceVisualPrefab;
    [SerializeField] private GameObject enemyIndicatorPrefab;
    [SerializeField] private float faceVisualOffset = 0.01f;

    private Transform _faceVisualContainer;

    // Fast O(1) lookup by face ID for pathfinding and gameplay
    public Dictionary<int, FaceData> FacesById { get; private set; } = new Dictionary<int, FaceData>();
    public MapData CurrentMap { get; private set; }

    // Base Access Faces stored in a list for enemies to use.
    private List<FaceData> baseAccessFaces = new List<FaceData>();
    public List<FaceData> BaseAccessFaces => baseAccessFaces;

    private GameObject _debugContainer;
    private const string DEBUG_CONTAINER_NAME = "_EditorDebugFaces_DontSave";

    private void Awake()
    {
        TryLoadMap();
    }

    private void Start()
    {
        SetAllFacesActive(facesStartActive);
    }

    #if UNITY_EDITOR
    private void OnEnable()
    {
        // Refresh nodes both in Edit Mode and when entering Play Mode in the Editor
        EditorApplication.delayCall += RefreshEditorNodes;
    }

    private void OnDisable()
    {
        ClearDebugNodes();
    }

    private void OnValidate()
    {
        // Allow toggling showDebugNodes live during Editor Play Mode as well
        EditorApplication.delayCall += RefreshEditorNodes;
    }

    private bool IsValidTargetForDebugNodes()
    {
        // 1. Block the Prefab asset sitting in the Project folder
        if (PrefabUtility.IsPartOfPrefabAsset(this)) return false;

        // 2. Block hidden background preview scenes
        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded) return false;

        // 3. Optionally block Prefab Isolation Mode (double-clicking the prefab)
        if (!allowInPrefabIsolationMode && PrefabStageUtility.GetPrefabStage(gameObject) != null) return false;

        return true;
    }

    private void RefreshEditorNodes()
    {
        if (this == null || !isActiveAndEnabled)
            return;

        if (!IsValidTargetForDebugNodes())
        {
            ClearDebugNodes();
            return;
        }

        // Do not reload an existing runtime map.
        if (!Application.IsPlaying(gameObject) || CurrentMap == null)
        {
            TryLoadMap();
        }

        if (showDebugNodes)
            GenerateDebugNodes();
        else
            ClearDebugNodes();
    }
#endif

    private void TryLoadMap()
    {
        if (mapJsonFile != null)
        {
            LoadMap(mapJsonFile.text);
        }
        else if (Application.isPlaying)
        {
            Debug.LogError("Map JSON file is not assigned on " + gameObject.name, this);
        }
    }

    private void LoadMap(string jsonText)
    {
        ClearFaceVisuals();

        CurrentMap = JsonUtility.FromJson<MapData>(jsonText);

        FacesById.Clear();
        baseAccessFaces.Clear();

        if (CurrentMap == null || CurrentMap.faces == null)
        {
            Debug.LogError("Failed to parse MapData JSON.");
            return;
        }

        foreach (FaceData face in CurrentMap.faces)
        {
            if (face.neighbors == null)
                face.neighbors = new FaceNeighbors();

            if (face.topologicalNeighbors == null)
                face.topologicalNeighbors = new List<int>();

            if (face.state == null)
                face.state = new FaceState();

            if (face.typeIndex == (int)FaceType.BaseAccess)
                baseAccessFaces.Add(face);

            FacesById[face.faceId] = face;
        }

        InitializeWiredRows();

        if (Application.IsPlaying(gameObject))
            GenerateFaceVisuals();

        Debug.Log(
            $"Loaded map {CurrentMap.meshName} " +
            $"with {CurrentMap.faceCount} faces."
        );
    }

    public void SetAllFacesActive(bool enabled)
    {
        if (CurrentMap == null || CurrentMap.faces == null)
            return;
        
        foreach (FaceData face in CurrentMap.faces)
        {
            face.state.active = enabled;
        }
    }

    private void InitializeWiredRows()
    {
        if (CurrentMap == null || CurrentMap.faces == null)
            return;

        // Create a sorted copy without modifying the original face list.
        List<FaceData> sortedFaces = new List<FaceData>(CurrentMap.faces);

        // Sort from North to South.
        sortedFaces.Sort((a, b) => b.center.y.CompareTo(a.center.y));

        int currentRow = -1;
        float currentRowY = float.PositiveInfinity;

        foreach (FaceData face in sortedFaces)
        {
            // Detect the beginning of a new row.
            if (Mathf.Abs(face.center.y - currentRowY) > rowTolerance)
            {
                currentRow++;
                currentRowY = face.center.y;
            }

            // Wire only the first N rows.
            face.state.wired = currentRow < initialWiredRows;
        }
    }
    

    /// <summary>
    /// All faces start non visible by default.
    /// </summary>
    private void GenerateFaceVisuals()
    {
        ClearFaceVisuals();

        if (faceVisualPrefab == null)
        {
            Debug.LogError("Face Visual Prefab is not assigned!", this);
            return;
        }

        if (CurrentMap == null || CurrentMap.faces == null)
        {
            Debug.LogError("No map data available!", this);
            return;
        }

        _faceVisualContainer = new GameObject("FaceVisuals").transform;
        if (!Application.IsPlaying(gameObject))
        {
            _faceVisualContainer.gameObject.hideFlags = HideFlags.DontSave;
        }
        _faceVisualContainer.SetParent(transform, false);

        foreach (FaceData face in CurrentMap.faces)
        {
            if (face.typeIndex == (int)FaceType.Placeable)
            {
                MapFaceVisual visual = Instantiate(
                    faceVisualPrefab,
                    _faceVisualContainer
                ).GetComponent<MapFaceVisual>();

                visual.gameObject.name = $"FaceVisual_{face.faceId}";

                Vector3 normal = face.normal.normalized;
                visual.transform.localPosition = face.center + normal * faceVisualOffset;
                visual.transform.localRotation = normal != Vector3.zero
                    ? Quaternion.LookRotation(normal)
                    : Quaternion.identity;

                visual.SetSize(face.size);
                visual.gameObject.SetActive(true);

                face.state.VisualInstance = visual;
                face.state.active = false;
            }
            else if (face.typeIndex == (int)FaceType.Walkable)
            {
                if (enemyIndicatorPrefab == null) continue;

                GameObject inst = Instantiate(enemyIndicatorPrefab, _faceVisualContainer);
                inst.name = $"EnemyIndicator_{face.faceId}";

                MapInput.PlaceObjectOnFaceInstantly(inst, face);
                inst.transform.localScale = new Vector3(face.size.x, 0.1f, face.size.y);

                face.state.EnemyIndicatorInstance = inst.GetComponent<EnemyIndicator>();
                face.state.EnemyIndicatorInstance.SetupForFace(face, FacesById);
            }
        }

        Debug.Log($"Generated {_faceVisualContainer.childCount} face visuals.", this);
    }

    private void ClearFaceVisuals()
    {
        // Clear the references stored in the face states.
        if (CurrentMap != null && CurrentMap.faces != null)
        {
            foreach (FaceData face in CurrentMap.faces)
            {
                if (face.state != null)
                {
                    face.state.VisualInstance = null;
                    face.state.EnemyIndicatorInstance = null;
                }
            }
        }

        if (_faceVisualContainer == null) return;

        if (Application.IsPlaying(gameObject))
        {
            _faceVisualContainer.gameObject.SetActive(false);
            Destroy(_faceVisualContainer.gameObject);
        }
        else
        {
            DestroyImmediate(_faceVisualContainer.gameObject);
        }

        _faceVisualContainer = null;
    }


    /// <summary>
    /// Helper to find the closest face to a raycast hit point on the mesh.
    /// </summary>
    public FaceData GetClosestFace(Vector3 position)
    {
        FaceData closest = null;
        float minSqrDist = float.MaxValue;

        foreach (FaceData face in CurrentMap.faces)
        {
            float sqrDist = (face.center - position).sqrMagnitude;
            if (sqrDist < minSqrDist)
            {
                minSqrDist = sqrDist;
                closest = face;
            }
        }
        return closest;
    }

    private void OnDrawGizmos()
    {
        if (showDebugNodes)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawSphere(transform.position, .5f);
        }
    }

#if UNITY_EDITOR
    public void GenerateDebugNodes()
    {
        ClearDebugNodes();

        if (!IsValidTargetForDebugNodes()) return;
        if (CurrentMap == null || CurrentMap.faces == null) return;

        _debugContainer = new GameObject(DEBUG_CONTAINER_NAME);
        _debugContainer.transform.SetParent(transform, false);
        _debugContainer.hideFlags = HideFlags.DontSave;

        foreach (FaceData face in CurrentMap.faces)
        {
            GameObject faceObj = new GameObject($"Face_{face.faceId}");
            faceObj.transform.SetParent(_debugContainer.transform, false);
            faceObj.hideFlags = HideFlags.DontSave;

            // Assumes face.center is local to the object; change to .position if world space
            faceObj.transform.localPosition = face.center;
            if (face.normal != Vector3.zero)
            {
                faceObj.transform.localRotation = Quaternion.LookRotation(face.normal);
            }

            MapFaceNode node = faceObj.AddComponent<MapFaceNode>();
            node.data = face;
        }
    }

    public void ClearDebugNodes()
    {
        if (_debugContainer != null)
        {
            DestroyImmediate(_debugContainer);
            _debugContainer = null;
        }

        // Cleanup any leftover containers after a script recompile
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == DEBUG_CONTAINER_NAME)
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }
#endif
}
