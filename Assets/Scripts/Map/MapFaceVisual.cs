using System.Collections;
using UnityEngine;

public class MapFaceVisual : MonoBehaviour
{
    public bool IsVisible => areVFXVisible;
    
    [SerializeField] private bool startsVisible = true;

    [Header("Visual References")]
    [SerializeField] private Transform visualRoot;

    [Header("Wiring VFX (Scene References)")]
    [SerializeField] private MeshRenderer wiredVFX;
    [SerializeField] private MeshRenderer unwiredVFX;
    [SerializeField] private MeshRenderer unlockVFX;

    [Header("Animation Settings")]
    [SerializeField] private float fadeLerpSpeed = 8f;
    [SerializeField] private float unlockGrowSpeed = 5f;

    // Cache property ID as an integer instead of looking up strings every frame
    private static readonly int GlobalAlphaId = Shader.PropertyToID("_GlobalAlpha");
    private MaterialPropertyBlock propBlock;

    private bool wasWired = false;
    private bool areVFXVisible = true;

    // Track current alpha states for smooth interpolation
    private float wiredAlpha = 0f;
    private float unwiredAlpha = 1f;
    private float unlockAlpha = 0f;

    // Unlock burst animation state
    private bool isUnlockAnimating = false;
    private bool isUnlockGrowing = false;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();

        // Initialize starting states cleanly without instantiating anything
        unwiredAlpha = 0f;
        wiredAlpha = 0f;
        unlockAlpha = 0f;

        ApplyAlpha(unwiredVFX, unwiredAlpha);
        ApplyAlpha(wiredVFX, wiredAlpha);
        ApplyAlpha(unlockVFX, unlockAlpha);
        SetAllVFXVisible(startsVisible);

        if (unlockVFX != null)
        {
            unlockVFX.transform.localScale = Vector3.zero;
        }
    }
    
    private void Update()
    {
        float fadeT = 1f - Mathf.Exp(-fadeLerpSpeed * Time.unscaledDeltaTime);

        float targetWiredAlpha = (areVFXVisible && wasWired) ? 1f : 0f;
        float targetUnwiredAlpha = (areVFXVisible && !wasWired) ? 1f : 0f;

        wiredAlpha = SmoothStepAlpha(wiredVFX, wiredAlpha, targetWiredAlpha, fadeT);
        unwiredAlpha = SmoothStepAlpha(unwiredVFX, unwiredAlpha, targetUnwiredAlpha, fadeT);

        UpdateUnlockVFX(fadeT);
    }

    /// <summary>
    /// /!\ This function should not be used by anything else than FaceData/MapDataLoader.
    /// </summary>
    public void SetSize(Vector2 size)
    {
        if (visualRoot != null)
        {
            visualRoot.localScale = new Vector3(size.x, size.y, 0.1f);
        }
    }

    /// <summary>
    /// /!\ This function should not be used by anything else than FaceData/MapDataLoader.
    /// </summary>
    public void SetWired(bool wired, GameObject occupiedBy)
    {
        if (occupiedBy != null)
        {
            Destroy(this.gameObject);
            return;
        }

        // Trigger the pooled unlock VFX animation when transitioning to wired
        if (!wasWired && wired && unlockVFX != null)
        {
            unlockVFX.gameObject.SetActive(true);
            unlockVFX.transform.localScale = Vector3.zero;
            unlockAlpha = 0f;
            isUnlockAnimating = true;
            isUnlockGrowing = true;
        }

        wasWired = wired;
    }

    /// <summary>
    /// /!\ This function should not be used by anything else than FaceData/MapDataLoader.
    /// Smoothly fades all VFX in or out using their _GlobalAlpha shader property.
    /// </summary>
    public void SetAllVFXVisible(bool isVisible)
    {
        areVFXVisible = isVisible;
    }

    private void UpdateUnlockVFX(float fadeT)
    {
        if (unlockVFX == null || !isUnlockAnimating) return;

        float growT = 1f - Mathf.Exp(-unlockGrowSpeed * Time.unscaledDeltaTime);

        if (isUnlockGrowing)
        {
            if ((unlockVFX.transform.localScale - Vector3.one).sqrMagnitude >= 0.0001f)
            {
                unlockVFX.transform.localScale = Vector3.Lerp(unlockVFX.transform.localScale, Vector3.one, growT);
                unlockAlpha = Mathf.Lerp(unlockAlpha, areVFXVisible ? 1f : 0f, growT);
            }
            else
            {
                unlockVFX.transform.localScale = Vector3.one;
                isUnlockGrowing = false;
            }
        }
        else
        {
            unlockAlpha = Mathf.Lerp(unlockAlpha, 0f, fadeT);

            if (unlockAlpha <= 0.001f)
            {
                unlockAlpha = 0f;
                isUnlockAnimating = false;
                ApplyAlpha(unlockVFX, 0f);
                unlockVFX.gameObject.SetActive(false);
                return;
            }
        }

        // Respect global visibility toggle even mid-burst
        float finalUnlockAlpha = areVFXVisible ? unlockAlpha : 0f;
        ApplyAlpha(unlockVFX, finalUnlockAlpha);
    }

    private float SmoothStepAlpha(MeshRenderer targetRenderer, float current, float target, float t)
    {
        if (targetRenderer == null) return current;

        // Avoid redundant shader updates if already at target
        if (Mathf.Abs(current - target) <= 0.001f)
        {
            if (current != target)
            {
                current = target;
                ApplyAlpha(targetRenderer, current);
            }

            // Disable renderer GameObject when completely invisible to save draw calls
            bool shouldBeActive = current > 0f;
            if (targetRenderer.gameObject.activeSelf != shouldBeActive)
            {
                targetRenderer.gameObject.SetActive(shouldBeActive);
            }
            return current;
        }

        if (!targetRenderer.gameObject.activeSelf)
        {
            targetRenderer.gameObject.SetActive(true);
        }

        current = Mathf.Lerp(current, target, t);
        ApplyAlpha(targetRenderer, current);
        return current;
    }

    private void ApplyAlpha(MeshRenderer targetRenderer, float alpha)
    {
        if (targetRenderer == null) return;

        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetFloat(GlobalAlphaId, alpha);
        targetRenderer.SetPropertyBlock(propBlock);
    }
}
