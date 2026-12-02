using UnityEngine;

public class MapDefaultState : IState<MapInput>
{   
    public void Enter(MapInput context)
    {
        
    }

    public void Update(MapInput context)
    {
        // Debug.Log("MapDefaultState");

        // if (RaycastUtility.RaycastFromCameraToMouse(
        //     context.camera,
        //     out RaycastHit hit,
        //     Mathf.Infinity,
        //     context.sphereColliderLayer
        // ))
        // {
        //     Vector3 hitPos = hit.point;
        //     FaceData closestFace = context.mapDataLoader.GetClosestFace(hitPos);

        //     if (closestFace.typeIndex != (int)FaceType.Placeable)
        //         return;

        //     if (context.placeAction.action.WasPressedThisFrame())
        //     {
        //         if (closestFace.state.occupied)
        //             context.stateMachine.ChangeState<MapUpgradeState>();
        //         else
        //             context.stateMachine.ChangeState<MapPlacementState>();
        //     }
        // }    
    }

    public void Exit(MapInput context)
    {
        
    }
}
