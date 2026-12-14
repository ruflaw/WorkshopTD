using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFader : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 15f;
    public bool useUnscaledDeltaTime = false;
    public bool startsVisible = true;

    private bool visible = true;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        visible = startsVisible;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
        canvasGroup.alpha = visible ? 1f : 0f;
    }

    private void Update()
    {
        canvasGroup.alpha = Mathf.Lerp(
            canvasGroup.alpha,
            visible ? 1f : 0f,
            fadeSpeed * (useUnscaledDeltaTime ? Time.unscaledDeltaTime : Time.deltaTime)
        );
    }

    public void FadeIn()
    {
        visible = true;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void FadeOut()
    {
        visible = false;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public bool Toggle()
    {
        visible = !visible;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
        return visible;
    }
}
