using System.Collections;
using UnityEngine;

public class MapVisuals : MonoBehaviour 
{ 
    [SerializeField] private Renderer[] atmosphereRenderers; 
    [SerializeField] private Health mapHealth;

    [Header("Flash Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashDuration = 0.35f;

    private Color[] originalColors;
    private MaterialPropertyBlock propBlock;
    private Coroutine flashCoroutine;

    private static readonly int AtmosphereColorID = Shader.PropertyToID("_AtmosphereColor");

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
        originalColors = new Color[atmosphereRenderers.Length];

        for (int i = 0; i < atmosphereRenderers.Length; i++)
        {
            Renderer rend = atmosphereRenderers[i];
            if (rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(AtmosphereColorID))
            {
                originalColors[i] = rend.sharedMaterial.GetColor(AtmosphereColorID);
            }
            else
            {
                originalColors[i] = Color.white;
            }
        }
    }

    private void Start() 
    { 
        if (mapHealth != null)
            mapHealth.OnDamageTaken += OnMapDamageTaken; 
    } 

    private void OnDestroy()
    {
        if (mapHealth != null)
            mapHealth.OnDamageTaken -= OnMapDamageTaken;
    }

    private void OnMapDamageTaken(float damage) 
    { 
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashAtmosphereRoutine());
    } 

    private IEnumerator FlashAtmosphereRoutine()
    {
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flashDuration);

            for (int i = 0; i < atmosphereRenderers.Length; i++)
            {
                Renderer rend = atmosphereRenderers[i];
                if (rend == null) continue;

                Color currentColor = Color.Lerp(damageColor * 3f, originalColors[i], t);
                
                rend.GetPropertyBlock(propBlock);
                propBlock.SetColor(AtmosphereColorID, currentColor);
                rend.SetPropertyBlock(propBlock);
            }

            yield return null;
        }

        for (int i = 0; i < atmosphereRenderers.Length; i++)
        {
            Renderer rend = atmosphereRenderers[i];
            if (rend == null) continue;

            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor(AtmosphereColorID, originalColors[i]);
            rend.SetPropertyBlock(propBlock);
        }

        flashCoroutine = null;
    }
}
