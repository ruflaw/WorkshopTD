using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MapDataLoader dataLoader;
    [SerializeField] private MapWaveManager waveManager;
    [SerializeField] private MainHUD mainHud;
    [SerializeField] private CanvasGroup mainMenuCanvasGroup;

    private MapInput mapInput;
    private Transform cameraArm;
    private bool animationStarted = false;

    [Header("Debug")]
    [SerializeField] private bool skipAnimations = false;

    [Header("Animation")]
    [SerializeField] private float slowRotateSpeed = 10f;
    [SerializeField] private float slowPitchSpeed = 5f;
    [SerializeField] private float mainMenuFadeSpeed = 15f;

    [Header("Start Rotation")]
    [Min(0.01f)]
    [SerializeField] private float rotationDuration = 3f;

    [SerializeField] private int fullYawRotations = 3;
    [SerializeField] private int fullPitchRotations = 2;

    private float rotationElapsed;

    private float startYaw;
    private float startPitch;

    private float targetYaw;
    private float targetPitch;

    private float idleYaw;
    private float idlePitch;



    private void Awake()
    {
        mapInput = waveManager.GetComponent<MapInput>();
        cameraArm = mapInput.cameraArm.transform;

        mapInput.enabled = false;

        idleYaw = cameraArm.eulerAngles.y;
        idlePitch = cameraArm.eulerAngles.x;
    }

    private void Update()
    {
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
        mainMenuCanvasGroup.alpha = Mathf.Lerp(
            mainMenuCanvasGroup.alpha,
            0f,
            mainMenuFadeSpeed * Time.deltaTime
        );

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

        mainMenuCanvasGroup.interactable = false;
        mainMenuCanvasGroup.blocksRaycasts = false;
    }

    public void StartGame()
    {
        mapInput.SyncCameraRotation();
        mapInput.enabled = true;

        dataLoader.SetAllFacesActive(true);
        waveManager.StartAllWaves();

        mainHud.targetAlpha = 1f;

        Destroy(gameObject);
    }

    public void OnOptionsButtonPressed()
    {
        if (animationStarted)
            return;

        Debug.Log("To implement!");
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
