using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Menu))]
public class MainMenu : MonoBehaviour
{
    public static bool AutoStartOnLoad = false;

    [Header("References")]
    [SerializeField] private MapDataLoader dataLoader;
    [SerializeField] private MapWaveManager waveManager;
    [SerializeField] private MainHUD mainHud;
    [SerializeField] private PauseMenu pauseMenu;

    [Header("Transitions")]
    [SerializeField] private Menu optionsMenu;

    private MapInput mapInput;
    private Transform cameraArm;
    private bool animationStarted = false;

    [Header("Debug")]
    [SerializeField] private bool skipAnimations = false;

    [Header("Animation")]
    [SerializeField] private float slowRotateSpeed = 10f;
    [SerializeField] private float slowPitchSpeed = 5f;

    [Header("Start Rotation")]
    [Min(0.01f)]
    [SerializeField] private float rotationDuration = 3f;

    [SerializeField] private int fullYawRotations = 3;
    [SerializeField] private int fullPitchRotations = 2;

    private Menu menu;
    private float rotationElapsed;

    private float startYaw;
    private float startPitch;

    private float targetYaw;
    private float targetPitch;

    private float idleYaw;
    private float idlePitch;

    private void Awake()
    {
        menu = GetComponent<Menu>();
        mapInput = waveManager.GetComponent<MapInput>();
        cameraArm = mapInput.cameraArm.transform;

        optionsMenu.canvasGroupFader.startsVisible = false;

        mapInput.enabled = false;
        pauseMenu.enabled = false;

        idleYaw = cameraArm.eulerAngles.y;
        idlePitch = cameraArm.eulerAngles.x;

    }

    private void Update()
    {
        if (AutoStartOnLoad)
        {
            OnStartButtonPressed();
            AutoStartOnLoad = false; // resets for next time
            return;
        }

        if (animationStarted)
        {
            UpdateStartAnimation();
        }
        else
        {
            idleYaw += slowRotateSpeed * Time.deltaTime;
            idlePitch += slowPitchSpeed * Time.deltaTime;

            cameraArm.rotation = Quaternion.Euler(
                idlePitch,
                idleYaw,
                0f
            );
        }
    }

    private void UpdateStartAnimation()
    {
        rotationElapsed += Time.deltaTime;

        float t = Mathf.Clamp01(
            rotationElapsed / rotationDuration
        );

        // Quintic ease-out: very fast at first,
        // followed by a smooth deceleration.
        float easedT = 1f - Mathf.Pow(1f - t, 5f);

        float yaw = Mathf.Lerp(startYaw, targetYaw, easedT);
        float pitch = Mathf.Lerp(startPitch, targetPitch, easedT);

        cameraArm.rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (t >= 1f)
            StartGame();
    }

    public void OnStartButtonPressed()
    {
        if (animationStarted)
            return;

        if (skipAnimations)
        {
            StartGame();
            return;
        }

        menu.canvasGroupFader.FadeOut();

        Vector3 direction =
            waveManager.FirstSpawner.position - cameraArm.position;

        if (direction.sqrMagnitude < 0.000001f)
            return;

        Quaternion desiredRotation =
            Quaternion.LookRotation(-direction.normalized, Vector3.up);

        Vector3 desiredAngles = desiredRotation.eulerAngles;

        startYaw = idleYaw;
        startPitch = idlePitch;

        targetYaw = startYaw
            + fullYawRotations * 360f
            + Mathf.DeltaAngle(startYaw, desiredAngles.y);

        targetPitch = startPitch
            + fullPitchRotations * 360f
            + Mathf.DeltaAngle(startPitch, desiredAngles.x);

        rotationElapsed = 0f;
        animationStarted = true;
    }

    public void StartGame()
    {
        mapInput.SyncCameraRotation();
        mapInput.enabled = true;

        mainHud.canvasGroupFader.FadeIn();
        mainHud.targetAlpha = 1f;

        dataLoader.SetAllFacesActive(true);
        waveManager.StartAllWaves();

        pauseMenu.enabled = true;

        Destroy(gameObject);
    }

    public void OnZooButtonPressed()
    {
        SceneManager.LoadScene("ZOO");
    }

    public void OnOptionsButtonPressed()
    {
        if (animationStarted)
            return;

        menu.canvasGroupFader.FadeOut();

        optionsMenu.canvasGroupFader.FadeIn();
        optionsMenu.GoBackRequested += BackToMainMenu;

        Debug.Log("To implement!");
    }

    public void BackToMainMenu()
    {
        optionsMenu.GoBackRequested -= BackToMainMenu;
        menu.canvasGroupFader.FadeIn();
    }

    public void OnQuitButtonPressed()
    {
        if (animationStarted)
            return;

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
