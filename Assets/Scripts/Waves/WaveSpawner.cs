using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private MapDataLoader dataLoader;
    
    [HideInInspector] public Wave[] waves;

    #if UNITY_EDITOR
    public void OnDrawGizmos()
    {
        if (dataLoader == null) return;
        if (!dataLoader.didAwake) return;
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(GetClosestFace().center, 0.04f);
    }

    #endif

    public FaceData GetClosestFace() => dataLoader.GetClosestFace(transform.position);
}
