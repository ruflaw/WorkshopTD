using UnityEngine;
using UnityEngine.InputSystem;

public class MapInput : MonoBehaviour
{
    [SerializeField] internal GameObject cameraArm;
    [SerializeField] internal Camera camera;
    [SerializeField] private PopupMenu upgradePopupMenu;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject inputCubePrefab;

    [Header("Orbit Actions")]
    [SerializeField] private InputActionReference mousePressOrbitAction;
    [SerializeField] private InputActionReference orbitAction; // Bound to Gamepad Right Stick (Vector2)

    [Header("Zoom")]
    [SerializeField] private InputActionReference zoomAction; // Bound to Scroll Wheel (Vector2)
    [SerializeField] private float minZoom = 10.5f; // Furthest distance
    [SerializeField] private float maxZoom = 1.5f;  // Closest distance
    [SerializeField] private float minFov = 40f; // FOV when fully zoomed in (at maxZoom)
    [SerializeField] private float maxFov = 60f; // FOV when fully zoomed out (at minZoom)
    [SerializeField] private float zoomSensitivity = 0.02f;

    [Header("Object Placement")]
    [SerializeField] internal InputActionReference placeAction;
    [SerializeField] internal LayerMask sphereColliderLayer;
    [SerializeField] internal float objectPlacementLerpSpeed = 30f;
    [SerializeField] internal float objectPlacementInvalidLerpSpeed = 0.4f;

    [Header("Player Settings")]
    [SerializeField] private float mouseSensitivity = 0.2f;
    [SerializeField] private float controllerSensitivity = 120f;
    [SerializeField] private float smoothTime = 0.12f; // Lower = snappier, Higher = floatier

    private float targetYaw;
    private float targetPitch;
    private float currentYaw;
    private float currentPitch;

    private float targetZoom;
    private float zoomVelocity;

    internal MapDataLoader mapDataLoader;
    internal MapCurrencyManager currencyManager;

    internal MapInputCube inputCube;

    private FaceData currentAimedFace = null;
    public FaceData CurrentAimedFace => currentAimedFace;

    private void Start()
    {
        // Input & PopupMenu
        inputCube = Instantiate(inputCubePrefab).GetComponent<MapInputCube>();
        inputCube.state = MapInputCube.State.EmptyUnlocked;
        
        if (cameraArm != null)
        {
            Vector3 startAngles = cameraArm.transform.eulerAngles;
            targetYaw = currentYaw = startAngles.y;
            targetPitch = currentPitch = startAngles.x;
        }

        if (camera != null)
        {
            targetZoom = Mathf.Clamp(
                Mathf.Abs(camera.transform.localPosition.z), maxZoom, minZoom);
        }

        mapDataLoader = GetComponent<MapDataLoader>();
        currencyManager = GetComponent<MapCurrencyManager>();
        
        Vector3 localPos = camera.transform.localPosition;
        localPos.z = -targetZoom;
        camera.transform.localPosition = localPos;

        camera.fieldOfView = minFov;
    }

    private void OnEnable()
    {
        mousePressOrbitAction.action.Enable();
        orbitAction.action.Enable();
        zoomAction.action.Enable();
    }

    private void OnDisable()
    {
        mousePressOrbitAction.action.Disable();
        orbitAction.action.Disable();
        zoomAction.action.Disable();
    }

    public void Update()
    {
        HandleOrbit();
        // HandleZoom();
        HandleFaceSelection();
    }

    private bool currentlyOrbitingCam = false;

    private void HandleOrbit()
    {
        currentlyOrbitingCam = false;
        if (cameraArm == null) return;

        Vector2 rotationDelta = Vector2.zero;

        // Mouse Drag Orbit
        if (mousePressOrbitAction.action.IsPressed() && Mouse.current != null)
        {
            currentlyOrbitingCam = true;
            rotationDelta += Mouse.current.delta.ReadValue() * mouseSensitivity;
        }

        // Controller Stick Orbit
        Vector2 stickInput = orbitAction.action.ReadValue<Vector2>();
        if (stickInput.sqrMagnitude > 0.001f)
        {
            currentlyOrbitingCam = true;
            rotationDelta += stickInput * (controllerSensitivity * Time.deltaTime);
        }

        // Smooth rotation
        targetYaw += rotationDelta.x;
        targetPitch = Mathf.Clamp(
            targetPitch - rotationDelta.y, -90f, 90f);

        float t = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.0001f, smoothTime));
        currentYaw = Mathf.Lerp(currentYaw, targetYaw, t);
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, t);

        cameraArm.transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
    }

    private void HandleZoom()
    {
        if (camera == null) return;

        Vector2 zoomInputVec = zoomAction.action.ReadValue<Vector2>();
        float zoomInput = zoomInputVec.y;
        if (Mathf.Abs(zoomInput) > 0.001f)
        {
            targetZoom -= zoomInput * zoomSensitivity;
            targetZoom = Mathf.Clamp(targetZoom, maxZoom, minZoom);
        }

        Vector3 localPos = camera.transform.localPosition;
        float currentDistance = Mathf.Abs(localPos.z);
        float smoothDistance = Mathf.SmoothDamp(currentDistance, targetZoom, ref zoomVelocity, smoothTime);

        localPos.z = -smoothDistance;
        camera.transform.localPosition = localPos;

        float zoomPercent = Mathf.InverseLerp(maxZoom, minZoom, smoothDistance);
        camera.fieldOfView = Mathf.Lerp(minFov, maxFov, zoomPercent);
    }

    private void HandleFaceSelection()
    {
        currentAimedFace = null;

        if (currentlyOrbitingCam)
        {
            inputCube.targetScale = Vector3.zero;
            upgradePopupMenu.visible = false;
            return;
        }

        if (RaycastUtility.RaycastFromCameraToMouse(
            camera,
            out RaycastHit hit,
            Mathf.Infinity,
            sphereColliderLayer
        ))
        {
            Vector3 hitPos = hit.point;
            FaceData closest = mapDataLoader.GetClosestFace(hitPos);
            currentAimedFace = closest;

            static bool NonPlaceableFace(FaceData f) => f.typeIndex != (int)FaceType.Placeable;
            static bool FaceInactive(FaceData f) => !f.state.active;
            
            if (closest != null || NonPlaceableFace(closest) || FaceInactive(closest))
            {
                upgradePopupMenu.visible = false;
                inputCube.targetScale = Vector3.zero;
                return;
            }

            inputCube.targetScale = new Vector3(
                closest.size.x,
                0.01f,
                closest.size.y
            );

            PlaceObjectOnFace(inputCube.gameObject, closest, 0.005f);
            upgradePopupMenu.visible = false;

            // Change color of the input cube based on whether the face is wired yet or not/upgradable or not.
            // For upgrade validation, see MainHUD
            if (currentAimedFace.state.wired)
            {
                if (currentAimedFace.state.occupiedBy != null)
                {
                    if (currentAimedFace.state.occupiedBy.TryGetComponent<TowerUpgrade>(out var towerUpgrade))
                    {
                        var cost = towerUpgrade.upgradedPrefab.GetComponent<Cost>().cost;
                        if (cost > currencyManager.Amount)
                        {                       
                            inputCube.state = MapInputCube.State.OccupiedCannotUpgrade;
                            return;
                        }
                        
                        // Show Upgrade State & Popup Menu with said cost.
                        inputCube.state = MapInputCube.State.OccupiedCanUpgrade;
                        upgradePopupMenu.visible = true;
                        upgradePopupMenu.target3DPosition = currentAimedFace.center;
                        upgradePopupMenu.SetText("Upgrade (E) " + cost);
                    }
                    else
                    {
                        inputCube.state = MapInputCube.State.OccupiedMaxUpgrade;
                    }
                }
                else
                {
                    inputCube.state = MapInputCube.State.EmptyUnlocked;
                }
            }
            else
            {
                inputCube.state = MapInputCube.State.EmptyLocked;
            }
        }
        else
        {
            upgradePopupMenu.visible = false;
            inputCube.targetScale = Vector3.zero;
        }
    }

    // TODO: Move these in state files
    public void PlaceObjectOnFace(GameObject gameObject, FaceData face, float verticalOffset = 0f)
    {
        // Offset the target position outward along the face's normal
        Vector3 targetPosition = face.center + (face.normal * verticalOffset);

        gameObject.transform.position = Vector3.Lerp(
            gameObject.transform.position,
            targetPosition,
            Time.deltaTime * objectPlacementLerpSpeed
        );

        Vector3 poleAxis = Vector3.up;
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, face.normal).normalized;

        if (tangentNorth != Vector3.zero)
        {
            gameObject.transform.rotation = Quaternion.LookRotation(tangentNorth, face.normal);
        }
    }


    public void PlaceObjectOnFaceInstantly(GameObject gameObject, FaceData face)
    {
        gameObject.transform.position = face.center;
        Vector3 poleAxis = Vector3.up; 
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, face.normal).normalized;            
        if (tangentNorth != Vector3.zero)
        {
            gameObject.transform.rotation = Quaternion.LookRotation(tangentNorth, face.normal);
        }
    }

    public void PlaceInsideSphere(GameObject gameObject)
    {
        gameObject.transform.position = Vector3.Lerp(
            gameObject.transform.position,
            Vector3.zero,
            Time.deltaTime * objectPlacementInvalidLerpSpeed
        );
    }
}
