using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MapFaceNode : MonoBehaviour
{
    public FaceData data;

    private void OnDrawGizmos()
    {
        if (data == null) return;

        Color baseColor;

        switch ((FaceType)data.typeIndex)
        {
            case FaceType.Placeable:
                if (data.state.wired)
                {
                    baseColor = (data.state.occupiedBy != null) ? Color.green : Color.white;
                }
                else
                {
                    baseColor = Color.orange;
                }
                
                break;

            case FaceType.Walkable:
                baseColor = Color.green;
                // Add more lines here
                break;

            case FaceType.EnemySpawnPoint:
                baseColor = Color.magenta;
                break;

            case FaceType.NotAvailable:
                baseColor = Color.black;
                break;

            case FaceType.BaseAccess:
                baseColor = Color.red;
                break;

            default:
                baseColor = Color.gray;
                break;
        }

        // 1. Align local Z (forward) with North tangent and local Y (up) with data.normal
        Vector3 normal = data.normal.normalized;
        if (normal == Vector3.zero) normal = Vector3.up;

        Vector3 poleAxis = Vector3.up;
        Vector3 tangentNorth = Vector3.ProjectOnPlane(poleAxis, normal).normalized;

        // Fallback if normal is pointing straight up or straight down at the poles
        Quaternion planeRotation = tangentNorth != Vector3.zero
            ? Quaternion.LookRotation(tangentNorth, normal)
            : Quaternion.FromToRotation(Vector3.up, normal);

        // 2. Apply position and North-aligned rotation to the Gizmos matrix
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, planeRotation, Vector3.one);

        // 3. Draw the 0.04 x 0.04 plane
        Vector3 planeSize = new Vector3(0.05f, 0.001f, 0.05f);

        Gizmos.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0.35f);
        Gizmos.DrawCube(Vector3.zero, planeSize);

        Gizmos.color = baseColor;
        Gizmos.DrawWireCube(Vector3.zero, planeSize);

        // 4. Restore matrix
        Gizmos.matrix = oldMatrix;

        // Draw normal ray
        // Gizmos.DrawRay(transform.position, normal * 0.06f);

// #if UNITY_EDITOR
//         Handles.color = baseColor;
//         Handles.Label(transform.position - normal * 0.02f, data.id.ToString());
// #endif
    }
}
