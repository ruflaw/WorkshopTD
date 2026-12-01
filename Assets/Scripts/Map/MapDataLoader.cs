using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

#region JSON Data Models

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
    public int id;
    public int materialIndex;
    public string type;
    public Vector3 center;
    public Vector3 normal;
    public List<int> neighbors;
}

public enum TileType : int
{
    Placeable = 0,
    Walkable = 1,
    Unplaceable = 2
}

#endregion

[ExecuteAlways]
public class MapDataLoader : MonoBehaviour
{
    [Header("Assign Exported JSON")]
    [SerializeField] private TextAsset mapJsonFile;
    
    // Fast O(1) lookup by face ID for pathfinding and gameplay
    public Dictionary<int, FaceData> FacesById { get; private set; } = new Dictionary<int, FaceData>();
    public MapData CurrentMap { get; private set; }

    private void Awake()
    {
        TryLoadMap();
    }

    private void OnValidate()
    {
        // Runs in the Editor whenever you assign or change mapJsonFile in the Inspector
        if (!Application.isPlaying)
        {
            TryLoadMap();
        }
    }

    private void TryLoadMap()
    {
        if (mapJsonFile != null)
        {
            LoadMap(mapJsonFile.text);
        }
        else if (Application.isPlaying)
        {
            // Only log an error in Play Mode so you don't get spammed while setting up the prefab
            Debug.LogError("Map JSON file is not assigned on " + gameObject.name, this);
        }
    }

    public void LoadMap(string jsonText)
    {
        CurrentMap = JsonUtility.FromJson<MapData>(jsonText);
        
        if (FacesById == null) FacesById = new Dictionary<int, FaceData>();
        FacesById.Clear();

        if (CurrentMap == null || CurrentMap.faces == null)
        {
            Debug.LogError("Failed to parse MapData JSON.");
            return;
        }

        foreach (FaceData face in CurrentMap.faces)
        {
            FacesById[face.id] = face;
        }

        Debug.Log($"Loaded map '{CurrentMap.meshName}' with {CurrentMap.faceCount} faces.");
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

    private void OnDrawGizmosSelected()
    {
        if (CurrentMap == null || CurrentMap.faces == null) return;

        foreach (FaceData face in CurrentMap.faces)
        {
            Gizmos.color = (TileType)face.materialIndex switch
            {
                TileType.Placeable => Color.white,
                TileType.Walkable => Color.green,
                TileType.Unplaceable => Color.yellow,
                _ => Color.gray
            };

            Vector3 worldCenter = face.center;
            // Vector3 normal = GetFaceWorldNormal(face);
            // Gizmos.DrawRay(
            //     worldCenter,
            //     normal * 0.2f
            // );

            Gizmos.DrawSphere(worldCenter, 0.04f);
            
            #if UNITY_EDITOR
            Handles.color = Gizmos.color;
            Handles.Label(worldCenter, face.id.ToString());
            #endif
        }
    }
}
