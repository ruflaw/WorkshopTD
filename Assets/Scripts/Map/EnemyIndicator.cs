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

    [Header("State Visuals")]
    [SerializeField] private GameObject fencesParentObject;

    [SerializeField]
    private IndicatorState inactiveState = new IndicatorState
    {
        color = Color.gray,
        emissionIntensity = 0.5f
    };

    [SerializeField]
    private IndicatorState activeState = new IndicatorState
    {
        color = new Color(0f, 0.8f, 1f, 1f),
        emissionIntensity = 2f
    };

    [SerializeField]
    private IndicatorState enemyState = new IndicatorState
    {
        color = Color.red,
        emissionIntensity = 5f
    };

    [Header("Animation")]
    [SerializeField] private float transitionSpeed = 20f;

    [Header("Enemy State")]
    [SerializeField, Min(0f)] private float enemyResetDelay = 0.5f;

    public enum Type
    {
        Inactive,
        Active,
        Enemy
    }

    private MeshRenderer[] fenceRenderers;
    private MaterialPropertyBlock propBlock;

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionId = Shader.PropertyToID("_Emission");

    private Color currentColor;
    private Color targetColor;

    private float currentEmission;
    private float targetEmission;

    private Type currentType;
    private float lastEnemyTime;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();

        fenceRenderers = fencesParentObject != null
            ? fencesParentObject.GetComponentsInChildren<MeshRenderer>(true)
            : Array.Empty<MeshRenderer>();

        SetType(Type.Inactive);

        currentColor = targetColor;
        currentEmission = targetEmission;

        ApplyProperties(currentColor, currentEmission);
    }

    private void Update()
    {
        // Return to Active when no enemy has refreshed the timer.
        if (currentType == Type.Enemy &&
            Time.time - lastEnemyTime >= enemyResetDelay)
        {
            SetType(Type.Active);
        }

        float t = transitionSpeed * Time.deltaTime;

        currentColor = Color.Lerp(
            currentColor,
            targetColor,
            t
        );

        currentEmission = Mathf.Lerp(
            currentEmission,
            targetEmission,
            t
        );

        ApplyProperties(currentColor, currentEmission);
    }

    private void ApplyProperties(Color color, float emission)
    {
        foreach (MeshRenderer renderer in fenceRenderers)
        {
            if (renderer == null || !renderer.gameObject.activeInHierarchy)
                continue;

            renderer.GetPropertyBlock(propBlock);

            propBlock.SetColor(ColorId, color);
            propBlock.SetFloat(EmissionId, emission);

            renderer.SetPropertyBlock(propBlock);
        }
    }

    public void SetType(Type t)
    {
        currentType = t;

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

                // Refresh the reset timer on every call.
                lastEnemyTime = Time.time;
                break;
        }
    }

    public void SetupForFace(
        FaceData face,
        Dictionary<int, FaceData> facesById)
    {
        if (face == null || fencesParentObject == null || facesById == null)
            return;

        foreach (Transform child in fencesParentObject.transform)
        {
            if (!Enum.TryParse<FaceDirection>(
                child.name, true, out var direction))
                continue;

            int neighborId = face.GetNeighbor(direction);

            bool hasPassableNeighbor =
                neighborId != -1 &&
                facesById.TryGetValue(neighborId, out FaceData neighbor) &&
                (FaceType)neighbor.typeIndex is
                    FaceType.Walkable or
                    FaceType.EnemySpawnPoint or
                    FaceType.BaseAccess;

            child.gameObject.SetActive(!hasPassableNeighbor);
        }
    }
}
