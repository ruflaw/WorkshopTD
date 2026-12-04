
public class MapDefaultState : IState<MapInput>
{   
    public const float SCALE_TRANSITION_SPEED = 20f;

    public void Enter(MapInput context)
    {
        
    }

    public void Update(MapInput context)
    {
        // Debug.Log("MapDefaultState");
        if (context.ClickedAtPlaceableFace(out var closestFace))
        {
            if (closestFace.state.occupied)
            {       
                
            }
            else
            {
                context.stateMachine.ChangeState<MapPlacementState>();
                context.placementPopupMenu.target3DPosition = closestFace.center;
                context.placementPopupMenu.visible = true;
            }
        }
    }

    public void Exit(MapInput context)
    {
        
    }
}
