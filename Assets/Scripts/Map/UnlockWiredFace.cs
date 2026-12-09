using UnityEngine;

public class UnlockWiredFace : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float growLerpSpeed = 5f;

    private Material mat;
    private float targetAlpha = 1f;
    private float currentAlpha = 0f;

    void Start()
    {
        transform.localScale = Vector3.zero;
        mat = meshRenderer.material;
    }

    void Update()
    {
        if (Vector3.Distance(transform.localScale, Vector3.one) >= 0.01f)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.one,
                growLerpSpeed * Time.deltaTime
            );

            targetAlpha = 1f;
        }
        else
        {
            targetAlpha = 0f;
        }

        currentAlpha = Mathf.Lerp(
            currentAlpha,
            targetAlpha,
            growLerpSpeed * Time.deltaTime
        );
        mat.SetFloat("_GlobalAlpha", currentAlpha);
    }
}
