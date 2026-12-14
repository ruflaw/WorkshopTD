using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Menu))]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private MapInput mapInput;
    [SerializeField] private InputActionReference pauseAction;

    private float previousTimeScale = 1f;
    
    private Menu menu;

    private void Awake()
    {
        menu = GetComponent<Menu>();
    }

    private void Update()
    {
        if (pauseAction.action.WasPressedThisFrame())
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        var paused = menu.canvasGroupFader.Toggle();
        mapInput.enabled = !paused;

        if (paused)
            previousTimeScale = Time.timeScale;

        Time.timeScale = paused ? 0f : previousTimeScale;
    }

    public void RestartLevel()
    {
        TogglePause();
        MainMenu.AutoStartOnLoad = true; // ugly but working :D
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMainMenuButtonPressed()
    {
        TogglePause();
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
