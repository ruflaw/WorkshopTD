using System;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public CanvasGroupFader canvasGroupFader;

    public event Action GoBackRequested;

    private void Awake()
    {
        canvasGroupFader.useUnscaledDeltaTime = true;
    }

    public void InvokeGoBackRequested()
    {
        GoBackRequested?.Invoke();
        canvasGroupFader.FadeOut();
    }
}
