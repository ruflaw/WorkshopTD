using UnityEngine;
using System.Collections.Generic;

public class MapInputCube : MonoBehaviour
{
    public enum State
    {
        EmptyUnlocked,
        EmptyLocked,
        OccupiedCanUpgrade,
        OccupiedCannotUpgrade,
        OccupiedMaxUpgrade,
    }

    [SerializeField] private Dictionary<State, Material> materialDictionary;

    public const float SCALE_TRANSITION_SPEED = 20f;

    private MeshRenderer meshRenderer;

    public Vector3 targetScale = Vector3.zero;

    private State _state;
    public State state
    {
        get => _state;
        set
        {
            _state = value;
            if (!didAwake) return;

            if (materialDictionary.TryGetValue(value, out var mat))
            {
                //print("Material found broski");
                meshRenderer.material = mat;
            }
        }
    }

    private void Awake()
    {
        transform.localScale = targetScale;        
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * SCALE_TRANSITION_SPEED
        );
    }
}
