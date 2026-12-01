
using UnityEngine;

public class EnemyAerialMovement : MonoBehaviour, IEnemy
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float height = 0.2f;

    private MapDataLoader dataLoader;
    private FaceData targetFace;

    private Vector3 sphereCenter = Vector3.zero;
    private float sphereRadius;

    public void Init(MapDataLoader dataLoader, FaceData spawningFace)
    {
        this.dataLoader = dataLoader;

        // Calculate sphere radius from face center
        sphereRadius = Vector3.Distance(sphereCenter, spawningFace.center);

        // Add height above the sphere
        float movementRadius = sphereRadius + height;

        transform.position = sphereCenter +
            (spawningFace.center - sphereCenter).normalized * movementRadius;

        // Find the closest BaseAccessFace
        targetFace = null;
        float closestDistanceSqr = float.MaxValue;

        foreach (FaceData face in dataLoader.BaseAccessFaces)
        {
            float distanceSqr = (face.center - spawningFace.center).sqrMagnitude;

            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                targetFace = face;
            }
        }
    }

    void Update()
    {
        float movementRadius = sphereRadius + height;

        // Target position at the enemy's flying height
        Vector3 targetPosition = sphereCenter +
            (targetFace.center - sphereCenter).normalized * movementRadius;

        // Stop when close enough to target
        if (Vector3.Distance(transform.position, targetPosition) <= 0.01f)
            return;

        Vector3 radial =
            (transform.position - sphereCenter).normalized;

        Vector3 offset = targetPosition - transform.position;
        Vector3 toTarget = offset.normalized;

        // Project target direction onto sphere tangent plane
        Vector3 tangent =
            Vector3.ProjectOnPlane(toTarget, radial).normalized;

        Vector3 movement = tangent * speed * Time.deltaTime;

        Vector3 nextPosition = transform.position + movement;

        // Keep exactly at sphere radius + height
        nextPosition = sphereCenter +
            (nextPosition - sphereCenter).normalized * movementRadius;

        transform.position = nextPosition;

        // Orient toward direction of movement
        if (tangent.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(tangent, radial);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}
