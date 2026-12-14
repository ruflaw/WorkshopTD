using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Expands the wired area around the expansion tower.
/// </summary>
public class ExpansionTower : MonoBehaviour, ITower
{
    [SerializeField, Min(3)] private int expansionSize = 5;
    [SerializeField] private MeshRenderer[] meshRenderers;

    [Header("Color Settings")]
    [SerializeField] private Color unlockColor = Color.white;
    [SerializeField, Min(0f)] private float unlockColorIntensity = 1f;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField, Min(0f)] private float normalColorIntensity = 1f;

    [Header("Animation Settings")]
    [SerializeField] private float colorLerpSpeed = 8f;

    // Cache property ID as an integer instead of looking up strings every frame
    private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");
    private MaterialPropertyBlock propBlock;

    // Track current color state for smooth exponential interpolation
    private Color currentColor;
    private bool isColorAnimating = false;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();

        // Initialize starting state cleanly without instantiating anything
        currentColor = GetIntensifiedColor(normalColor, normalColorIntensity);
        ApplyColorToRenderers(currentColor);
    }

    public void Initialize(FaceData face, MapDataLoader dataLoader)
    {
        TriggerUnlockColor();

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

                foreach (FaceDirection direction in System.Enum.GetValues(typeof(FaceDirection)))
                {
                    int neighborId = current.GetNeighbor(direction);
                    if (neighborId == -1) continue;

                    if (!dataLoader.FacesById.TryGetValue(neighborId, out FaceData neighbor)) continue;
                    if (!visited.Add(neighbor)) continue;

                    neighbor.state.wired = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    private void Update()
    {
        if (!isColorAnimating) return;

        float fadeT = 1f - Mathf.Exp(-colorLerpSpeed * Time.unscaledDeltaTime);
        Color targetColor = GetIntensifiedColor(normalColor, normalColorIntensity);

        currentColor = SmoothStepColor(currentColor, targetColor, fadeT);
    }

    private void TriggerUnlockColor()
    {
        if (meshRenderers == null || meshRenderers.Length == 0) return;

        currentColor = GetIntensifiedColor(unlockColor, unlockColorIntensity);
        ApplyColorToRenderers(currentColor);
        isColorAnimating = true;
    }

    private Color SmoothStepColor(Color current, Color target, float t)
    {
        // Avoid redundant shader updates if already at target
        if (IsColorApproximatelyEqual(current, target, 0.001f))
        {
            if (current != target)
            {
                current = target;
                ApplyColorToRenderers(current);
            }

            isColorAnimating = false;
            return current;
        }

        current = Color.Lerp(current, target, t);
        ApplyColorToRenderers(current);
        return current;
    }

    private bool IsColorApproximatelyEqual(Color a, Color b, float threshold)
    {
        return Mathf.Abs(a.r - b.r) <= threshold &&
               Mathf.Abs(a.g - b.g) <= threshold &&
               Mathf.Abs(a.b - b.b) <= threshold &&
               Mathf.Abs(a.a - b.a) <= threshold;
    }

    private Color GetIntensifiedColor(Color baseColor, float intensity)
    {
        return new Color(
            baseColor.r * intensity,
            baseColor.g * intensity,
            baseColor.b * intensity,
            baseColor.a
        );
    }

    private void ApplyColorToRenderers(Color color)
    {
        if (meshRenderers == null) return;

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            if (meshRenderers[i] == null) continue;

            meshRenderers[i].GetPropertyBlock(propBlock, 0);
            propBlock.SetColor(ColorPropertyId, color);
            meshRenderers[i].SetPropertyBlock(propBlock, 0);
        }
    }
}
