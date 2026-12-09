using UnityEngine;

public class Shoot : MonoBehaviour
{
    public float damage = 10f;
    public float fireRate = 0.5f;

    public bool CanShoot => fireTimer <= 0f;

    private float fireTimer;

    private void Start()
    {
        fireTimer = 0f;
    }

    private void Update()
    {
        fireTimer = Mathf.Max(-1f, fireTimer - Time.deltaTime);
    }

    public void ConfirmShoot()
    {
        fireTimer = fireRate / FastenerPower.CurrentFactor;
    }
}
