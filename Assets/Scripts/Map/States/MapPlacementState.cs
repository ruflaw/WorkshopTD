
public class MapPlacementState : IState<MapInput>
{
    // public GameObject prefabToPlace;
    // private GameObject instance = null;

    // private Vector3 originalScale;
    // private Vector3 targetScale;

    // bool lastConfirmed = false;

    public void Enter(MapInput context)
    {

        // lastConfirmed = false;
        // instance = GameObject.Instantiate(prefabToPlace);

        // originalScale = instance.transform.localScale;
        // targetScale = originalScale;
    }

    public void Update(MapInput context)
    {
        if (context.ClickedAtPlaceableFace(out var closestFace))
        {
            
        }
        // if (instance == null)
        //     return;

        // instance.transform.localScale = Vector3.Lerp(
        //     instance.transform.localScale,
        //     targetScale,
        //     Time.deltaTime * SCALE_TRANSITION_SPEED
        // );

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
        //     {
        //         targetScale = Vector3.zero;
        //         return;
        //     }

        //     targetScale = originalScale;

        //     if (context.placeAction.action.WasPressedThisFrame()
        //         && !closestFace.state.occupied)
        //     {
        //         context.PlaceObjectOnFaceInstantly(instance, closestFace);
        //         closestFace.state.occupied = true;
        //         instance.transform.localScale = originalScale;

        //         lastConfirmed = true;

        //         // Remove tower cost from currency.
        //         TowerCost cost = instance.GetComponent<TowerCost>();
        //         context.GetComponent<MapCurrencyManager>().Add(-cost.cost);

        //         context.stateMachine.ChangeState<MapDefaultState>();
        //     }
        //     else
        //     {
        //         context.PlaceObjectOnFace(instance, closestFace);
        //     }
        // }
        // else
        // {
        //     targetScale = Vector3.zero;
        // }
    }

    public void Exit(MapInput context)
    {
        // if (!lastConfirmed && instance != null)
        //     GameObject.Destroy(instance);
    }
}
