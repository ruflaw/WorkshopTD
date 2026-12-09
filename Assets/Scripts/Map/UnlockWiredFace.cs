using UnityEngine;

public class UnlockWiredFace : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float growLerpSpeed = 5f;

    // Cache property ID as an integer instead of looking up strings every frame
    private static readonly int GlobalAlphaId = Shader.PropertyToID("_GlobalAlpha");

    private MaterialPropertyBlock propBlock;
    private float currentAlpha = 0f;
    private bool isGrowing = true;

    void Awake()
    {
        propBlock = new MaterialPropertyBlock();
    }

    void Start()
    {
        transform.localScale = Vector3.zero;
        ApplyAlpha(0f);
    }

    void Update()
    {
        // Frame-rate independent smoothing factor
        float t = 1f - Mathf.Exp(-growLerpSpeed * Time.deltaTime);

        if (isGrowing)
        {
            // Compare squared distance to avoid a square root calculation
            if ((transform.localScale - Vector3.one).sqrMagnitude >= 0.0001f)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, t);
                currentAlpha = Mathf.Lerp(currentAlpha, 1f, t);
            }
            else
            {
                transform.localScale = Vector3.one;
                isGrowing = false;
            }
        }
        else
        {
            currentAlpha = Mathf.Lerp(currentAlpha, 0f, t);

            // Stop running Update once the fade-out completes
            if (currentAlpha <= 0.001f)
            {
                currentAlpha = 0f;
                ApplyAlpha(0f);
                enabled = false;
                return;
            }
        }

        ApplyAlpha(currentAlpha);
    }

    private void ApplyAlpha(float alpha)
    {
        meshRenderer.GetPropertyBlock(propBlock);
        propBlock.SetFloat(GlobalAlphaId, alpha);
        meshRenderer.SetPropertyBlock(propBlock);
    }
}
