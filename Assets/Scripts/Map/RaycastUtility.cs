using UnityEngine;
using UnityEngine.InputSystem;

public static class RaycastUtility
{
    /// <summary>
    /// Casts a ray from the camera's transform position through the current mouse cursor position.
    /// </summary>
    public static bool RaycastFromCameraToMouse(
        Camera camera,
        out RaycastHit hit,
        float maxDistance = Mathf.Infinity,
        int layerMask = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.UseGlobal)
    {
        hit = default;

        if (camera == null || Mouse.current == null)
            return false;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 nearPlanePoint = new Vector3(mouseScreenPos.x, mouseScreenPos.y, camera.nearClipPlane);
        Vector3 worldMousePos = camera.ScreenToWorldPoint(nearPlanePoint);

        Vector3 origin = camera.transform.position;
        Vector3 direction = (worldMousePos - origin).normalized;

        return Physics.Raycast(origin, direction, out hit, maxDistance, layerMask, triggerInteraction);
    }
}
