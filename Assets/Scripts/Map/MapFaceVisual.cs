using UnityEngine;

public class MapFaceVisual : MonoBehaviour
{
    [Header("Visual References")]
    [SerializeField] private Transform visualRoot;

    [Header("Wiring VFX")]
    [SerializeField] private GameObject wiredVFX;
    [SerializeField] private GameObject unwiredVFX;

    public void SetSize(Vector2 size)
    {
        if (visualRoot != null)
        {
            visualRoot.localScale = new Vector3(
                size.x,
                size.y,
                0.1f
            );
        }
    }

    public void SetWired(bool wired, GameObject occupiedBy)
    {
        if (occupiedBy != null)
        {
            Destroy(this.gameObject);
            //wiredVFX.SetActive(false);
            //unwiredVFX.SetActive(false);
        }

        if (wiredVFX != null)
            wiredVFX.SetActive(wired);

        if (unwiredVFX != null)
            unwiredVFX.SetActive(!wired);
    }
}
