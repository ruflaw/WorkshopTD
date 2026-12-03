using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cameraTransform;

    public void Start()
    {
        if (Camera.main)
            cameraTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cameraTransform != null)
            transform.LookAt(transform.position + cameraTransform.forward);
    }
}
