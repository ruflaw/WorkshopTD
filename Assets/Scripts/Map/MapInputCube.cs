using System.Collections.Generic;
using UnityEngine;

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

    // Note: Standard Unity doesn't serialize Dictionaries natively without a plugin (like Odin) 
    // or a custom wrapper, so ensure you have a serializer or initialize this in code.
    [SerializeField]
    private Dictionary<State, Color> colorDictionary = new Dictionary<State, Color>();

    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float hdrIntensity = 2.0f;
    
    public const float SCALE_TRANSITION_SPEED = 20f;

    private MaterialPropertyBlock propBlock;

    private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");

    internal Vector3 targetScale = Vector3.zero;

    private State _state;
    public State state
    {
        get => _state;
        set
        {
            _state = value;
            if (!didAwake) return;

            UpdateColor();
        }
    }

    private void Awake()
    {
        transform.localScale = targetScale;
        propBlock = new MaterialPropertyBlock();

        // Ensure the initial state color is applied on Awake
        UpdateColor();
    }

    private void UpdateColor()
    {
        if (colorDictionary != null && colorDictionary.TryGetValue(_state, out var targetColor))
        {
            float factor = Mathf.Pow(2f, hdrIntensity);
            Color hdrColor = new Color(
                targetColor.r * factor,
                targetColor.g * factor,
                targetColor.b * factor,
                targetColor.a
            );

            meshRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(ColorPropertyId, hdrColor);
            meshRenderer.SetPropertyBlock(propBlock);
        }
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
