using System.Collections;
using UnityEngine;

/// <summary>
/// Unused class, SH_Texture doesn't yet support albedo color multiplication and only textures (WHY?? T_T)
/// </summary>
public class DamageFlash : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Leave empty to automatically grab all Renderers on this object and its children.")]
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Health healthComponent;

    [Header("Shader Property")]
    [Tooltip("The exact HDR shader color property reference to flash.")]
    [SerializeField] private string colorPropertyName = "SecondaryColor";

    [Header("Flash Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashIntensity = 3f;
    [SerializeField] private float flashDuration = 0.35f;

    private Color[] originalColors;
    private bool[] hasValidProperty;
    private MaterialPropertyBlock propBlock;
    private Coroutine flashCoroutine;
    private int colorPropertyID;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
        colorPropertyID = Shader.PropertyToID(colorPropertyName);

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            targetRenderers = GetComponentsInChildren<Renderer>();
        }

        if (healthComponent == null)
        {
            healthComponent = GetComponentInParent<Health>();
        }

        int count = targetRenderers.Length;
        originalColors = new Color[count];
        hasValidProperty = new bool[count];

        for (int i = 0; i < count; i++)
        {
            Renderer rend = targetRenderers[i];
            if (rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(colorPropertyID))
            {
                hasValidProperty[i] = true;
                originalColors[i] = rend.sharedMaterial.GetColor(colorPropertyID);
            }
            else
            {
                hasValidProperty[i] = false;
                originalColors[i] = Color.white;
            }
        }
    }

    private void OnEnable()
    {
        if (healthComponent != null)
            healthComponent.OnDamageTaken += OnDamageTaken;
    }

    private void OnDisable()
    {
        if (healthComponent != null)
            healthComponent.OnDamageTaken -= OnDamageTaken;

        ResetColors();
    }

    private void OnDamageTaken(float damage)
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float elapsed = 0f;
        Color hdrFlashColor = damageColor * flashIntensity;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flashDuration);

            for (int i = 0; i < targetRenderers.Length; i++)
            {
                Renderer rend = targetRenderers[i];
                if (rend == null || !hasValidProperty[i]) continue;

                Color currentColor = Color.Lerp(hdrFlashColor, originalColors[i], t);
                rend.GetPropertyBlock(propBlock);
                propBlock.SetColor(colorPropertyID, currentColor);
                rend.SetPropertyBlock(propBlock);
            }

            yield return null;
        }

        ResetColors();
        flashCoroutine = null;
    }

    private void ResetColors()
    {
        if (targetRenderers == null) return;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer rend = targetRenderers[i];
            if (rend == null || !hasValidProperty[i]) continue;

            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor(colorPropertyID, originalColors[i]);
            rend.SetPropertyBlock(propBlock);
        }
    }
}
