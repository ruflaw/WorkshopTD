using UnityEngine;
using System.Collections.Generic;

public class EnemyGround : MonoBehaviour, IEnemy
{
    [HideInInspector] public FaceData targetFace = null;

    [SerializeField] private float moveSpeed = 0.5f;

    private MapDataLoader dataLoader;

    private int lastVisitedFace = -1;

    private HashSet<int> visitedFaces = new HashSet<int>();

    // Preferred movement directions.
    // N -> NE -> E -> SE -> S -> SW -> W -> NW
    private static readonly FaceDirection[] Directions =
    {
        FaceDirection.N,
        FaceDirection.E,
        FaceDirection.S,
        FaceDirection.W,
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

        UpdateRotation(targetFace);
    }

    private void Update()
    {
        if (targetFace == null || dataLoader == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetFace.center,
            moveSpeed * Time.deltaTime
        );

        UpdateMovementRotation();

        if (transform.position == targetFace.center)
        {
            UpdateNextNeighborFace();
        }
    }

    private void UpdateNextNeighborFace()
    {
        if (targetFace == null || targetFace.neighbors == null)
            return;

        if (targetFace.typeIndex == (int)FaceType.BaseAccess)
            return;

        FaceData previousFace = targetFace;

        lastVisitedFace = targetFace.faceId;

        // Search in the predefined directional order.
        foreach (FaceDirection direction in Directions)
        {
            int neighborId = targetFace.GetNeighbor(direction);

            if (neighborId == -1)
                continue;

            // Avoid revisiting faces.
            if (visitedFaces.Contains(neighborId))
                continue;

            if (!dataLoader.FacesById.TryGetValue(
                neighborId, out FaceData nextFace))
                continue;

            // BaseAccess has priority over ordinary movement.
            // Fortunately always upwards from the current face so this works just fine.
            if (nextFace.typeIndex == (int)FaceType.BaseAccess)
            {
                MoveToFace(nextFace);
                return;
            }

            // Only walkable faces can be traversed.
            if (nextFace.typeIndex != (int)FaceType.Walkable)
                continue;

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
        if (lastVisitedFace == -1)
            return;

        if (!dataLoader.FacesById.TryGetValue(
            lastVisitedFace, out FaceData previousFace))
            return;

        Vector3 tangentNorth = GetTangentNorth(targetFace);
        Vector3 previousTangentNorth = GetTangentNorth(previousFace);

        if (tangentNorth == Vector3.zero ||
            previousTangentNorth == Vector3.zero)
            return;

        float percentPosition = Mathf.Clamp01(
            MathUtility.GetPercentageBetween(
                previousFace.center,
                targetFace.center,
                transform.position
            )
        );

        Quaternion startRotation = Quaternion.LookRotation(
            previousTangentNorth,
            previousFace.normal
        );

        Quaternion targetRotation = Quaternion.LookRotation(
            tangentNorth,
            targetFace.normal
        );

        transform.rotation = Quaternion.Slerp(
            startRotation,
            targetRotation,
            percentPosition
        );
    }
    
    private void UpdateRotation(FaceData face)
    {
        Vector3 tangentNorth = GetTangentNorth(face);

        if (tangentNorth == Vector3.zero)
            return;

        transform.rotation = Quaternion.LookRotation(
            tangentNorth,
            face.normal
        );
    }

    private Vector3 GetTangentNorth(FaceData face)
    {
        Vector3 tangentNorth = Vector3.ProjectOnPlane(
            Vector3.up,
            face.normal
        ).normalized;

        if (tangentNorth.sqrMagnitude < 0.001f)
        {
            tangentNorth = Vector3.ProjectOnPlane(
                Vector3.forward,
                face.normal
            ).normalized;
        }

        return tangentNorth;
    }
}
