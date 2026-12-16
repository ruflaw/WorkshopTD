using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Menu))]
public class OutcomeMenu : MonoBehaviour
{
    [SerializeField] private MapInput mapInput;
    
    [SerializeField] private Image outcomeImage;
    [SerializeField] private Health mapHealth;
    
    [SerializeField] private Sprite defeatSprite;
    [SerializeField] private Sprite victorySprite;
    
    private Menu menu;

    private void Awake()
    {
        menu = GetComponent<Menu>();
        mapHealth.OnDeath += OnDeathCallback;
        mapInput.GetComponent<MapWaveManager>().OnAllWavesCleared += OnWinCallback;
    }

    public void OnWinCallback()
    {
        ShowOutcomeMenu(true);
    }

    public void OnDeathCallback()
    {
        ShowOutcomeMenu(false);
    }

    public void ShowOutcomeMenu(bool victory)
    {
        outcomeImage.sprite = victory ? victorySprite : defeatSprite;
        
        menu.canvasGroupFader.FadeIn();
        mapInput.enabled = false;
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        MainMenu.AutoStartOnLoad = true; // ugly but working :D
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMainMenuButtonPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnQuitGameButtonPressed()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
