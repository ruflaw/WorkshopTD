using UnityEngine;
using System.Collections.Generic;

public class EnemyGround : MonoBehaviour
{
    [HideInInspector] public FaceData targetFace = null;
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float rotationSpeed = 360f;
    
    private MapDataLoader dataLoader;
    private HashSet<int> visitedFaces = new HashSet<int>();

    public void Init(FaceData face)
    {
        targetFace = face;
        dataLoader = GetComponent<Enemy>().dataLoader;
        UpdateNextNeighborFace();

        transform.position = face.center;

        Vector3 poleAxis = Vector3.up;
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, targetFace.normal).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(tangentNorth, targetFace.normal);
        transform.rotation = targetRotation;
    }

    void Update()
    {
        Vector3 targetPosition = targetFace.center;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        Vector3 poleAxis = Vector3.up;
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, targetFace.normal).normalized;
        
        if (tangentNorth != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(tangentNorth, targetFace.normal);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, targetPosition) <= 0.01f)
        {
            UpdateNextNeighborFace();
        }
    }

    private void UpdateNextNeighborFace()
    {
        if (targetFace == null || targetFace.neighbors == null) return;
        if (targetFace.typeIndex == (int)FaceType.BaseEntry) return;

        // Ensure the starting face is marked as visited
        visitedFaces.Add(targetFace.faceId);

        Vector3 currentPos = transform.TransformPoint(targetFace.center);
        Vector3 normal = transform.TransformDirection(targetFace.normal).normalized;

        Vector3 referenceUp = Camera.main != null ? Camera.main.transform.up : Vector3.up;
        Vector3 localUp = Vector3.ProjectOnPlane(referenceUp, normal).normalized;
        if (localUp.sqrMagnitude < 0.001f)
        {
            localUp = Vector3.ProjectOnPlane(Camera.main.transform.forward, normal).normalized;
        }

        var candidates = new List<(FaceData face, int priority, float angleDiff)>();

        foreach (int neighborId in targetFace.neighbors)
        {
            // Skip faces that have already been walked
            if (visitedFaces.Contains(neighborId)) continue;

            if (dataLoader.FacesById.TryGetValue(neighborId, out var nextFace))
            {
                if (nextFace.typeIndex == (int)FaceType.BaseEntry)
                {
                    targetFace = nextFace;
                    break;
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
                candidates.Add((nextFace, priority, angleDiff));
            }
        }

        if (candidates.Count == 0) return;

        candidates.Sort((a, b) =>
        {
            int cmp = a.priority.CompareTo(b.priority);
            return cmp != 0 ? cmp : a.angleDiff.CompareTo(b.angleDiff);
        });

        targetFace = candidates[0].face;
        visitedFaces.Add(targetFace.faceId);
    }
}
