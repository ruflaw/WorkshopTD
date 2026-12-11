using System;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public CanvasGroupFader canvasGroupFader;

    public event Action GoBackRequested;

    public void InvokeGoBackRequested()
    {
        GoBackRequested?.Invoke();
        canvasGroupFader.FadeOut();
    }
}
