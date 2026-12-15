using UnityEngine;
using System.Collections.Generic;

public class EnemyGround : MonoBehaviour, IEnemy
{
    [HideInInspector] public FaceData targetFace = null;
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float turnSpeed = 10f; // Added for smooth turning
    
    private MapDataLoader dataLoader;
    private int lastVisitedFace = -1;
    private HashSet<int> visitedFaces = new HashSet<int>();

    private float finalMoveSpeed;

    // Priority order: North -> East -> West -> South
    private static readonly FaceDirection[] Directions =
    {
        FaceDirection.N,
        FaceDirection.E,
        FaceDirection.W,
        FaceDirection.S,
    };

    public void Init(MapDataLoader dataLoader, FaceData spawningFace)
    {
        this.dataLoader = dataLoader;
        targetFace = spawningFace;

        visitedFaces.Clear();
        lastVisitedFace = -1;
        visitedFaces.Add(targetFace.faceId);

        UpdateNextNeighborFace();

        transform.position = spawningFace.center;
        SnapRotationToTarget();

        finalMoveSpeed = moveSpeed + Random.Range(-0.03f, 0.01f);
    }

    private void Update()
    {
        if (targetFace == null || dataLoader == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetFace.center,
            finalMoveSpeed * Time.deltaTime
        );

        // Destroy & damages map if reached the target on BaseAccess face.
        if (transform.position == targetFace.center && targetFace.typeIndex == (int)FaceType.BaseAccess)
        {
            GetComponent<DamageMapOnDeath>().enabled = true;
            GetComponent<Health>().Kill();
            return;
        }

        UpdateMovementRotation();

        if (transform.position == targetFace.center)
        {
            UpdateNextNeighborFace();
        }

        // Continuously update targetFace indicator
        if (targetFace.state.EnemyIndicatorInstance != null)
            targetFace.state.EnemyIndicatorInstance.SetType(EnemyIndicator.Type.Enemy);
    }

    private void UpdateNextNeighborFace()
    {
        if (targetFace == null || targetFace.neighbors == null) return;
        if (targetFace.typeIndex == (int)FaceType.BaseAccess) return;

        lastVisitedFace = targetFace.faceId;

        foreach (FaceDirection direction in Directions)
        {
            int neighborId = targetFace.GetNeighbor(direction);
            if (neighborId == -1) continue;

            // Skip already visited faces
            if (visitedFaces.Contains(neighborId)) continue;

            if (!dataLoader.FacesById.TryGetValue(neighborId, out FaceData nextFace)) continue;

            if (nextFace.typeIndex == (int)FaceType.BaseAccess)
            {
                MoveToFace(nextFace);
                return;
            }

            if (nextFace.typeIndex != (int)FaceType.Walkable) continue;

            MoveToFace(nextFace);
            return;
        }
    }

    private void MoveToFace(FaceData nextFace)
    {
        targetFace = nextFace;    
        visitedFaces.Add(targetFace.faceId);
    }

    private void UpdateMovementRotation()
    {
        if (lastVisitedFace == -1) return;
        if (!dataLoader.FacesById.TryGetValue(lastVisitedFace, out FaceData previousFace)) return;

        Vector3 startForward;
        Vector3 targetForward;

        // If heading to BaseAccess, aim upwards along the surface instead of along the path
        if (targetFace.typeIndex == (int)FaceType.BaseAccess)
        {
            startForward = GetUpwardForward(previousFace);
            targetForward = GetUpwardForward(targetFace);
        }
        else
        {
            Vector3 moveDirection = targetFace.center - previousFace.center;
            if (moveDirection.sqrMagnitude < 0.0001f) return;

            startForward = Vector3.ProjectOnPlane(moveDirection, previousFace.normal).normalized;
            targetForward = Vector3.ProjectOnPlane(moveDirection, targetFace.normal).normalized;
        }

        if (startForward == Vector3.zero || targetForward == Vector3.zero) return;

        float percentPosition = Mathf.Clamp01(
            MathUtility.GetPercentageBetween(
                previousFace.center,
                targetFace.center,
                transform.position
            )
        );

        Quaternion startRotation = Quaternion.LookRotation(startForward, previousFace.normal);
        Quaternion targetRotation = Quaternion.LookRotation(targetForward, targetFace.normal);
        Quaternion desiredRotation = Quaternion.Slerp(startRotation, targetRotation, percentPosition);

        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, turnSpeed * Time.deltaTime);
    }

    private void SnapRotationToTarget()
    {
        Vector3 forward;

        if (targetFace.typeIndex == (int)FaceType.BaseAccess)
        {
            forward = GetUpwardForward(targetFace);
        }
        else
        {
            Vector3 moveDirection = targetFace.center - transform.position;
            forward = Vector3.ProjectOnPlane(moveDirection, targetFace.normal).normalized;
        }

        if (forward == Vector3.zero)
        {
            forward = Vector3.ProjectOnPlane(Vector3.forward, targetFace.normal).normalized;
        }

        transform.rotation = Quaternion.LookRotation(forward, targetFace.normal);
    }

    private Vector3 GetUpwardForward(FaceData face)
    {
        Vector3 upward = Vector3.ProjectOnPlane(Vector3.up, face.normal).normalized;
        if (upward.sqrMagnitude < 0.001f)
        {
            upward = Vector3.ProjectOnPlane(Vector3.forward, face.normal).normalized;
        }
        return upward;
    }
}
