using UnityEngine;

public class CurrencyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float height = 0.2f;

    private Vector3 targetPos;
    private Vector3 sphereCenter = Vector3.zero;
    private float sphereRadius;
    private bool isInitialized = false;

    public void Init(Vector3 targetPos)
    {
        this.targetPos = targetPos;

        // Calculate sphere radius from the enemy's initial spawned position
        sphereRadius = Vector3.Distance(sphereCenter, transform.position);

        // Snap the enemy to the flying height above the sphere surface
        float movementRadius = sphereRadius + height;
        transform.position = sphereCenter + (transform.position - sphereCenter).normalized * movementRadius;

        isInitialized = true;
    }

    private void Start()
    {
        Init(new Vector3(0f, 1.1f, 0f));
    }

    void Update()
    {
        if (!isInitialized) return;

        float movementRadius = sphereRadius + height;

        // Project target position onto the enemy's flying altitude
        Vector3 targetPosition = sphereCenter + (targetPos - sphereCenter).normalized * movementRadius;

        // Stop when close enough to target
        if (Vector3.Distance(transform.position, targetPosition) <= 0.05f) return;

        Vector3 radial = (transform.position - sphereCenter).normalized;
        Vector3 toTarget = (targetPosition - transform.position).normalized;

        // Project target direction onto sphere tangent plane
        Vector3 tangent = Vector3.ProjectOnPlane(toTarget, radial).normalized;

        // Safeguard: If target is directly on the opposite side of the sphere (180 degrees), 
        // ProjectOnPlane returns Vector3.zero. Pick an arbitrary perpendicular axis to start curving.
        if (tangent.sqrMagnitude < 0.001f)
        {
            tangent = Vector3.Cross(radial, Vector3.right).normalized;
            if (tangent.sqrMagnitude < 0.001f)
                tangent = Vector3.Cross(radial, Vector3.forward).normalized;
        }

        Vector3 movement = tangent * speed * Time.deltaTime;
        Vector3 nextPosition = transform.position + movement;

        // Keep exactly at sphere radius + height
        nextPosition = sphereCenter + (nextPosition - sphereCenter).normalized * movementRadius;
        transform.position = nextPosition;

        // Orient toward direction of movement
        Quaternion targetRotation = Quaternion.LookRotation(tangent, radial);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
