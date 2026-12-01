using UnityEngine;

public static class MathUtility
{
    public static float GetPercentageBetween(Vector3 start, Vector3 end, Vector3 current)
    {
        Vector3 ab = end - start;
        Vector3 ac = current - start;
        
        float t = Vector3.Dot(ac, ab) / ab.sqrMagnitude;
        return Mathf.Clamp01(t);
    }
}
