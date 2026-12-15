using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Menu))]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private MapInput mapInput;
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private TimeContainer timeContainer;

    [Header("Transitions")]
    [SerializeField] private Menu optionsMenu;

    private float previousTimeScale = 1f;
    private bool optionsMenuOpen = false;

    private Menu menu;

    private void Awake()
    {
        menu = GetComponent<Menu>();

        optionsMenu.canvasGroupFader.startsVisible = false;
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
        if (optionsMenuOpen)
        {
            BackToPauseMenu();
            return;
        }

        var paused = menu.canvasGroupFader.Toggle();

        mapInput.enabled = !paused;
        timeContainer.enabled = !paused;

        if (paused)
            previousTimeScale = Time.timeScale;

        Time.timeScale = paused ? 0f : previousTimeScale;
    }

    public void OnOptionsButtonPressed()
    {
        if (optionsMenuOpen)
            return;

        optionsMenuOpen = true;

        menu.canvasGroupFader.FadeOut();

        optionsMenu.GoBackRequested += BackToPauseMenu;
        optionsMenu.canvasGroupFader.FadeIn();
    }

    public void BackToPauseMenu()
    {
        optionsMenu.GoBackRequested -= BackToPauseMenu;

        optionsMenuOpen = false;

        optionsMenu.canvasGroupFader.FadeOut();
        menu.canvasGroupFader.FadeIn();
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

    private void OnDestroy()
    {
        if (optionsMenu != null)
            optionsMenu.GoBackRequested -= BackToPauseMenu;
    }
}
