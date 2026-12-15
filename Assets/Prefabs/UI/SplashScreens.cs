using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreens : MonoBehaviour
{
    [SerializeField] private Sprite[] splashScreenImages;
    [SerializeField] private Image imageComponentToFill;
    [SerializeField] private CanvasGroupFader canvasGroupFader;

    private void Start()
    {
        StartCoroutine(ImageCoroutine());
    }

    private IEnumerator ImageCoroutine()
    {
        foreach (var spr in splashScreenImages)
        {
            imageComponentToFill.sprite = spr;
            canvasGroupFader.FadeIn();
            yield return new WaitForSeconds(1.5f);
            canvasGroupFader.FadeOut();
            yield return new WaitForSeconds(0.5f);
        }

        SceneManager.LoadScene("FinalScene");
        yield return null;
    }
}
