using UnityEngine;
using System.Collections.Generic;

public class EnemyGround : MonoBehaviour, IEnemy
{
    [HideInInspector] public FaceData targetFace = null;
    [SerializeField] private float moveSpeed = 0.5f;
    
    private MapDataLoader dataLoader;
    private int lastVisitedFace = -1;
    private HashSet<int> visitedFaces = new HashSet<int>();

    public void Init(MapDataLoader dataLoader, FaceData spawningFace)
    {
        this.dataLoader = dataLoader;
        targetFace = spawningFace;
        UpdateNextNeighborFace();

        transform.position = targetFace.center;

        Vector3 poleAxis = Vector3.up;
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, targetFace.normal).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(tangentNorth, targetFace.normal);
        transform.rotation = targetRotation;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetFace.center,
            moveSpeed * Time.deltaTime
        );

        if (dataLoader.FacesById.TryGetValue(
            lastVisitedFace, out FaceData previousFace))
        {
            Vector3 poleAxis = Vector3.up;
            Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, targetFace.normal).normalized;
            Vector3 previousTangentNorth = Vector3.ProjectOnPlane(poleAxis, previousFace.normal).normalized;

            if (tangentNorth != Vector3.zero)
            {
                var percentPosition = MathUtility.GetPercentageBetween(
                    previousFace.center,
                    targetFace.center,
                    transform.position
                );

                Quaternion startRotation = Quaternion.LookRotation(previousTangentNorth, previousFace.normal);
                Quaternion targetRotation = Quaternion.LookRotation(tangentNorth, targetFace.normal);
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, percentPosition);
            }   
        }

        if (Vector3.Distance(transform.position, targetFace.center) <= 0.01f)
            UpdateNextNeighborFace();
    }

    private void UpdateNextNeighborFace()
    {
        if (targetFace == null || targetFace.neighbors == null) return;
        if (targetFace.typeIndex == (int)FaceType.BaseAccess) return;

        // Ensure the starting face is marked as visited
        visitedFaces.Add(targetFace.faceId);
        lastVisitedFace = targetFace.faceId;

        Vector3 currentPos = transform.TransformPoint(targetFace.center);
        Vector3 normal = transform.TransformDirection(targetFace.normal).normalized;

        Vector3 referenceUp = Camera.main != null ? Camera.main.transform.up : Vector3.up;
        Vector3 localUp = Vector3.ProjectOnPlane(referenceUp, normal).normalized;
        if (localUp.sqrMagnitude < 0.001f)
        {
            localUp = Vector3.ProjectOnPlane(Camera.main != null ? Camera.main.transform.forward : Vector3.forward, normal).normalized;
        }

        var candidates = new List<(FaceData face, float centerY, int priority, float angleDiff)>();

        foreach (int neighborId in targetFace.neighbors)
        {
            // Skip faces that have already been walked
            if (visitedFaces.Contains(neighborId)) continue;

            if (dataLoader.FacesById.TryGetValue(neighborId, out var nextFace))
            {
                if (nextFace.typeIndex == (int)FaceType.BaseAccess)
                {
                    targetFace = nextFace;
                    visitedFaces.Add(targetFace.faceId);
                    return; // Fixed: return immediately so candidates[0] doesn't overwrite this
                }

                if (nextFace.typeIndex != (int)FaceType.Walkable) continue;

                Vector3 neighborPos = transform.TransformPoint(nextFace.center);
                Vector3 dirToNeighbor = Vector3.ProjectOnPlane(neighborPos - currentPos, normal).normalized;

                float signedAngle = Vector3.SignedAngle(localUp, dirToNeighbor, normal);
                float absAngle = Mathf.Abs(signedAngle);

                int priority;
                float targetAngle;

                if (absAngle <= 45f)
                {
                    priority = 0; // Top (around 0°)
                    targetAngle = 0f;
                }
                else if (signedAngle > 45f && signedAngle <= 135f)
                {
                    priority = 1; // Right (around +90°)
                    targetAngle = 90f;
                }
                else if (signedAngle < -45f && signedAngle >= -135f)
                {
                    priority = 2; // Left (around -90°)
                    targetAngle = -90f;
                }
                else
                {
                    priority = 3; // Down (around ±180°)
                    targetAngle = 180f;
                }

                float angleDiff = Mathf.Abs(Mathf.DeltaAngle(signedAngle, targetAngle));

                // Use nextFace.center.y for local Y, or neighborPos.y for world Y
                candidates.Add((nextFace, nextFace.center.y, priority, angleDiff));
            }
        }

        if (candidates.Count == 0) return;

        candidates.Sort((a, b) =>
        {
            // 1. Highest center.y takes top priority (descending order)
            int yCmp = b.centerY.CompareTo(a.centerY);
            if (yCmp != 0) return yCmp;

            // 2. Fallback to directional priority (Top -> Right -> Left -> Down)
            int prioCmp = a.priority.CompareTo(b.priority);
            if (prioCmp != 0) return prioCmp;

            // 3. Fallback to closest angle match
            return a.angleDiff.CompareTo(b.angleDiff);
        });

        targetFace = candidates[0].face;
        visitedFaces.Add(targetFace.faceId);
    }

}
