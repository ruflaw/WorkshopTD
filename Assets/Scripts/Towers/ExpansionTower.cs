using UnityEngine;

/// <summary>
/// Empty component placed on expansion tower to know what to do when placing it in MainHUD
/// </summary>
public class ExpansionTower : MonoBehaviour, ITower
{
    public void Initialize(FaceData face, MapDataLoader dataLoader)
    {
        // ------ 3X3 Expansion
        // foreach (FaceDirection direction in System.Enum.GetValues(typeof(FaceDirection)))
        // {
        //     int neighborId = face.GetNeighbor(direction);

        //     if (neighborId == -1)
        //         continue;

        //     if (dataLoader.FacesById.TryGetValue(neighborId, out FaceData neighbor))
        //     {
        //         neighbor.state.wired = true;
        //     }
        // }

        // ------ 5X5 Expansion
        foreach (FaceDirection direction in System.Enum.GetValues(typeof(FaceDirection)))
        {
            int neighborId = face.GetNeighbor(direction);

            if (!dataLoader.FacesById.TryGetValue(neighborId, out FaceData neighbor))
                continue;

            neighbor.state.wired = true;

            foreach (FaceDirection subDirection in System.Enum.GetValues(typeof(FaceDirection)))
            {
                int subNeighborId = neighbor.GetNeighbor(subDirection);

                if (dataLoader.FacesById.TryGetValue(subNeighborId, out FaceData subNeighbor))
                {
                    subNeighbor.state.wired = true;
                }
            }
        }

        face.state.wired = true; 
        face.state.RefreshVisual();
    }
}
