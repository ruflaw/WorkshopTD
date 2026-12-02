using UnityEngine;

public class MapPlacementState : IState<MapInput>
{   
    public void Enter(MapInput context)
    {
        
    }

    public void Update(MapInput context)
    {
        Debug.Log("MapPlacementState");
    }

    public void Exit(MapInput context)
    {
        
    }
}
