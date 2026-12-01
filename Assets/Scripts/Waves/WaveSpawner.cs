using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private MapDataLoader mapDataLoader;

    public Wave[] waves;

    public void OnDrawGizmos()
    {
        if (!mapDataLoader.didAwake) return;
        
        Gizmos.color = Color.magenta;
        FaceData closestFace = mapDataLoader.GetClosestFace(transform.position);
        
        Gizmos.DrawWireSphere(closestFace.center, 0.04f);
    }
}
