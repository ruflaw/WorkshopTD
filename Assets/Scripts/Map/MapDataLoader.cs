using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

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

public enum TileType
{
    Placeable = 0,
    Walkable = 1,
    Unplaceable = 2
}

#endregion

public class MapDataLoader : MonoBehaviour
{
    [Header("Assign Exported JSON")]
    [SerializeField] private TextAsset mapJsonFile;
    [SerializeField] private Transform meshTransform;
    [SerializeField] private Camera camera;

    // Fast O(1) lookup by face ID for pathfinding and gameplay
    public Dictionary<int, FaceData> FacesById { get; private set; } = new Dictionary<int, FaceData>();
    public MapData CurrentMap { get; private set; }

    private void Awake()
    {
        if (mapJsonFile != null)
        {
            LoadMap(mapJsonFile.text);
        }
        else
        {
            Debug.LogError("Map JSON file is not assigned on " + gameObject.name, this);
        }
    }

    public void LoadMap(string jsonText)
    {
        CurrentMap = JsonUtility.FromJson<MapData>(jsonText);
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
    /// Helper to convert local JSON center coordinates to Unity World Space.
    /// </summary>
    public Vector3 GetFaceWorldCenter(FaceData face)
    {
        return face.center;
    }

    public Vector3 GetFaceWorldNormal(FaceData face)
    {
        return face.normal;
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

    // Optional: Visualize tile types and neighbor connections in the Scene view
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

            Vector3 worldCenter = GetFaceWorldCenter(face);
            Vector3 normal = GetFaceWorldNormal(face);
            Gizmos.DrawRay(
                worldCenter,
                normal * 0.2f
            );

            Gizmos.DrawSphere(worldCenter, 0.04f);

            // // Draw lines to neighbor faces
            // if (FacesById != null && face.neighbors != null)
            // {
            //     Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
            //     foreach (int neighborId in face.neighbors)
            //     {
            //         if (FacesById.TryGetValue(neighborId, out FaceData neighbor))
            //         {
            //             Gizmos.DrawLine(worldCenter, GetFaceWorldCenter(neighbor));
            //         }
            //     }
            // }
        }
    }
}
