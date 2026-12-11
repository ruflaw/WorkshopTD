using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Expands the wired area around the expansion tower.
/// </summary>
public class ExpansionTower : MonoBehaviour, ITower
{
    [SerializeField, Min(3)] private int expansionSize = 5;

    public void Initialize(FaceData face, MapDataLoader dataLoader)
    {
        int radius = Mathf.Max(3, expansionSize) / 2;

        HashSet<FaceData> visited = new HashSet<FaceData>();
        Queue<FaceData> queue = new Queue<FaceData>();

        face.state.wired = true;
        visited.Add(face);
        queue.Enqueue(face);

        for (int depth = 0; depth < radius; depth++)
        {
            int count = queue.Count;

            for (int i = 0; i < count; i++)
            {
                FaceData current = queue.Dequeue();

                foreach (FaceDirection direction in
                    System.Enum.GetValues(typeof(FaceDirection)))
                {
                    int neighborId = current.GetNeighbor(direction);

                    if (neighborId == -1)
                        continue;

                    if (!dataLoader.FacesById.TryGetValue(
                        neighborId, out FaceData neighbor))
                        continue;

                    if (!visited.Add(neighbor))
                        continue;

                    neighbor.state.wired = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
    }
}