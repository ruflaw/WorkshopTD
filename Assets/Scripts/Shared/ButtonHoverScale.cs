using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScaleMultiplier = 1.06f;

    const float transitionSpeed = 20f;

    [Header("Optional")]
    [Tooltip("If assigned, the button will only scale if it is interactable.")]
    [SerializeField] private Selectable targetSelectable;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;

        // Automatically grab the Button/Selectable component if not manually assigned
        if (targetSelectable == null)
        {
            targetSelectable = GetComponent<Selectable>();
        }
    }

    private void Update()
    {
        // Smoothly interpolate toward the target scale (works even when Time.timeScale == 0)
        transform.localScale = Vector3.Lerp(
            transform.localScale, 
            targetScale, 
            Time.unscaledDeltaTime * transitionSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Don't scale if the button is disabled/non-interactable
        if (targetSelectable != null && !targetSelectable.interactable)
            return;

        targetScale = originalScale * hoverScaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    private void OnDisable()
    {
        // Reset scale immediately if the UI panel/button is turned off mid-hover
        targetScale = originalScale;
        transform.localScale = originalScale;
    }
}
