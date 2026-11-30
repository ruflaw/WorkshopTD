using UnityEngine;
using UnityEngine.InputSystem;

public class MapInput : MonoBehaviour
{
    [SerializeField] private GameObject cameraArm;
    [SerializeField] private GameObject cameraObject;

    [Header("Orbit Actions")]
    [SerializeField] private InputActionReference mousePressOrbitAction;
    [SerializeField] private InputActionReference orbitAction; // Bound to Gamepad Right Stick (Vector2)

    [Header("Zoom")]
    [SerializeField] private InputActionReference zoomAction; // Bound to Scroll Wheel (Vector2)
    [SerializeField] private float minZoom = 10.5f; // Furthest distance
    [SerializeField] private float maxZoom = 1.5f;  // Closest distance
    [SerializeField] private float zoomSensitivity = 0.02f;

    [Header("Settings")]
    [SerializeField] private float mouseSensitivity = 0.2f;
    [SerializeField] private float controllerSensitivity = 120f;
    [SerializeField] private float smoothTime = 0.12f; // Lower = snappier, Higher = floatier

    private float targetYaw;
    private float targetPitch;
    private float currentYaw;
    private float currentPitch;

    private float targetZoom;
    private float zoomVelocity;

    private void Start()
    {
        if (cameraArm != null)
        {
            Vector3 startAngles = cameraArm.transform.eulerAngles;
            targetYaw = currentYaw = startAngles.y;
            targetPitch = currentPitch = startAngles.x;
        }

        if (cameraObject != null)
        {
            targetZoom = Mathf.Clamp(Mathf.Abs(cameraObject.transform.localPosition.z), maxZoom, minZoom);
        }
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
        HandleZoom();
    }

    private void HandleOrbit()
    {
        if (cameraArm == null) return;

        Vector2 rotationDelta = Vector2.zero;

        // 1. Mouse Drag Orbit
        if (mousePressOrbitAction.action.IsPressed() && Mouse.current != null)
        {
            rotationDelta += Mouse.current.delta.ReadValue() * mouseSensitivity;
        }

        // 2. Controller Stick Orbit
        Vector2 stickInput = orbitAction.action.ReadValue<Vector2>();
        if (stickInput.sqrMagnitude > 0.001f)
        {
            rotationDelta += stickInput * (controllerSensitivity * Time.deltaTime);
        }

        // 3. Accumulate unrestricted yaw & pitch floats
        targetYaw += rotationDelta.x;
        targetPitch -= rotationDelta.y;

        // 4. Smoothly interpolate the angles themselves, then lock Z-roll to 0
        float t = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.0001f, smoothTime));
        currentYaw = Mathf.Lerp(currentYaw, targetYaw, t);
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, t);

        cameraArm.transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
    }

    private void HandleZoom()
    {
        if (cameraObject == null) return;

        Vector2 zoomInputVec = zoomAction.action.ReadValue<Vector2>();
        float zoomInput = zoomInputVec.y;
        if (Mathf.Abs(zoomInput) > 0.001f)
        {
            targetZoom -= zoomInput * zoomSensitivity;
            targetZoom = Mathf.Clamp(targetZoom, maxZoom, minZoom);
        }

        Vector3 localPos = cameraObject.transform.localPosition;
        float currentDistance = Mathf.Abs(localPos.z);
        float smoothDistance = Mathf.SmoothDamp(currentDistance, targetZoom, ref zoomVelocity, smoothTime);

        localPos.z = -smoothDistance;
        cameraObject.transform.localPosition = localPos;
    }
}
