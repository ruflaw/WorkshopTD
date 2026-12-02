using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    #if UNITY_EDITOR
    [SerializeField] private MapDataLoader dataLoader;
    #endif
    [HideInInspector] public Wave[] waves;

    #if UNITY_EDITOR
    public void OnDrawGizmos()
    {
        if (dataLoader == null) return;
        if (!dataLoader.didAwake) return;
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(GetClosestFace().center, 0.04f);
    }

    public FaceData GetClosestFace() => dataLoader.GetClosestFace(transform.position);
    #endif
}
