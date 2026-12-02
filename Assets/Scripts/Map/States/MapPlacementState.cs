using UnityEngine;

public class MapPlacementState : IState<MapInput>
{
    public GameObject prefabToPlace;
    private GameObject instance = null;

    bool lastConfirmed = false;

    public void Enter(MapInput context)
    {
        lastConfirmed = false;
        instance = GameObject.Instantiate(prefabToPlace);
    }

    public void Update(MapInput context)
    {
        if (RaycastUtility.RaycastFromCameraToMouse(
            context.camera,
            out RaycastHit hit,
            Mathf.Infinity,
            context.sphereColliderLayer
        ))
        {
            Vector3 hitPos = hit.point;
            FaceData closestFace = context.mapDataLoader.GetClosestFace(hitPos);

            if (closestFace.typeIndex != (int)FaceType.Placeable)
            {
                context.PlaceInsideSphere(instance);
                return;   
            }

            if (context.placeAction.action.WasPressedThisFrame() 
                && !closestFace.state.occupied)
            {
                context.PlaceObjectOnFaceInstantly(instance, closestFace);
                closestFace.state.occupied = true;
                
                lastConfirmed = true;

                // Remove tower cost from currency.
                TowerCost cost = instance.GetComponent<TowerCost>();
                context.GetComponent<MapCurrencyManager>().Add(-cost.cost);

                context.stateMachine.ChangeState<MapDefaultState>();
            }
            else
            {
                context.PlaceObjectOnFace(instance, closestFace);
            }
        }
    }

    public void Exit(MapInput context)
    {
        if (!lastConfirmed && instance != null)
            GameObject.Destroy(instance);
    }
}
