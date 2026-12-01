using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private MapDataLoader dataLoader;

    public Wave[] waves;

    public void OnDrawGizmos()
    {
        if (!dataLoader.didAwake) return;
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(GetClosestFace().center, 0.04f);
    }

    public FaceData GetClosestFace() => dataLoader.GetClosestFace(transform.position);
}
