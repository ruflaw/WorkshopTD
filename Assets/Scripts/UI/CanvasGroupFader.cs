using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFader : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 15f;
    [SerializeField] private bool startsVisible = true;

    private bool visible = true;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        visible = startsVisible;
        canvasGroup.alpha = startsVisible ? 1f : 0f;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        canvasGroup.alpha = Mathf.Lerp(
            canvasGroup.alpha,
            visible ? 1f : 0f,
            fadeSpeed * Time.deltaTime
        );
    }

    public void FadeIn() => visible = true;
    public void FadeOut() => visible = false;
}
