using TMPro;
using UnityEngine;

public class PopupMenu : MonoBehaviour
{
    [SerializeField] private RectTransform rootRectTransform;
    [SerializeField] private Vector3 screenOffset = new Vector3(0f, 70f, 0f);
    [SerializeField] private TextMeshProUGUI tmp;

    [HideInInspector] public Vector3 target3DPosition;
    [HideInInspector] public bool visible = false;

    private const float POPUP_TRANSLATION_SPEED = 600f;
    private const float SCALE_TRANSITION_SPEED = 20f;

    private void Start()
    {
        rootRectTransform.localScale = visible ? Vector3.one : Vector3.zero;
    }

    public void SetText(string txt)
    {
        tmp.text = txt;
    }

    private void Update()
    {   
        rootRectTransform.localScale = Vector3.MoveTowards(
            rootRectTransform.localScale,
            visible ? Vector3.one : Vector3.zero,
            SCALE_TRANSITION_SPEED * Time.unscaledDeltaTime
        );

        Vector3 screenPos = Camera.main.WorldToScreenPoint(target3DPosition);  
        rootRectTransform.position = Vector3.Lerp(
            rootRectTransform.position,
            screenPos + screenOffset,
            SCALE_TRANSITION_SPEED * 1.5f * Time.unscaledDeltaTime
        );
    }
}
