using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIndicator : MonoBehaviour
{
    [Serializable]
    public struct IndicatorState
    {
        [ColorUsage(true, true)] public Color color;
        [Range(0f, 200f)] public float emissionIntensity;
    }

    [Header("Layout")]
    [SerializeField] private float size = 0.15f;
    [SerializeField] private List<GameObject> towers;

    [Header("State Visuals")]
    [SerializeField] private IndicatorState inactiveState = new IndicatorState 
    { 
        color = Color.gray, 
        emissionIntensity = 0.5f 
    };
    [SerializeField] private IndicatorState activeState = new IndicatorState 
    { 
        color = new Color(0f, 0.8f, 1f, 1f), 
        emissionIntensity = 2f 
    };
    [SerializeField] private IndicatorState enemyState = new IndicatorState 
    { 
        color = Color.red, 
        emissionIntensity = 5f 
    };

    [Header("Animation")]
    [SerializeField] private float transitionSpeed = 20f;

    public enum Type
    {
        Inactive,
        Active,
        Enemy
    }

    private readonly List<MeshRenderer> meshRenderers = new List<MeshRenderer>();
    private MaterialPropertyBlock propBlock;

    // Exact property IDs matching Custom/EnemyIndicator shader
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionId = Shader.PropertyToID("_Emission");

    private Color currentColor;
    private Color targetColor;
    private float currentEmission;
    private float targetEmission;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
    }

    private void Start()
    {
        UpdatePositions();
        SetType(Type.Inactive);

        // Snap immediately to initial state on Start
        currentColor = targetColor;
        currentEmission = targetEmission;
        ApplyProperties(currentColor, currentEmission);
    }

    private void Update()
    {
        if (meshRenderers.Count == 0) return;

        float t = transitionSpeed * Time.deltaTime;
        currentColor = Color.Lerp(currentColor, targetColor, t);
        currentEmission = Mathf.Lerp(currentEmission, targetEmission, t);

        ApplyProperties(currentColor, currentEmission);
    }

    private void ApplyProperties(Color color, float emission)
    {
        for (int i = 0; i < meshRenderers.Count; i++)
        {
            if (meshRenderers[i] == null) continue;

            meshRenderers[i].GetPropertyBlock(propBlock);
            propBlock.SetColor(ColorId, color);
            propBlock.SetFloat(EmissionId, emission);
            meshRenderers[i].SetPropertyBlock(propBlock);
        }
    }

    private void UpdatePositions()
    {
        if (towers == null) return;
        meshRenderers.Clear();

        Vector3[] offsets =
        {
            new Vector3(size, 0f, size),
            new Vector3(-size, 0f, size),
            new Vector3(size, 0f, -size),
            new Vector3(-size, 0f, -size)
        };

        int count = Mathf.Min(towers.Count, offsets.Length);

        for (int i = 0; i < count; i++)
        {
            if (towers[i] == null) continue;

            towers[i].transform.localPosition = offsets[i];

            var meshRenderer = towers[i].GetComponentInChildren<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderers.Add(meshRenderer);
            }
        }
    }

    public void SetType(Type t)
    {
        switch (t)
        {
            case Type.Inactive:
                targetColor = inactiveState.color;
                targetEmission = inactiveState.emissionIntensity;
                break;
            case Type.Active:
                targetColor = activeState.color;
                targetEmission = activeState.emissionIntensity;
                break;
            case Type.Enemy:
                targetColor = enemyState.color;
                targetEmission = enemyState.emissionIntensity;
                break;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (towers != null && towers.Count > 0)
        {
            UpdatePositions();
        }
    }
#endif
}
