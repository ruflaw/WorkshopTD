using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TeslaTower : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;
    [SerializeField] private GameObject vfxObject;

    private Shoot shoot;

    private void Awake()
    {
        shoot = GetComponent<Shoot>();
        vfxObject.SetActive(false);
    }

    private void Update()
    {
        if (detector.ActiveHurtboxes.Count == 0)
        {
            vfxObject.SetActive(false);
            return;
        }
        
        vfxObject.SetActive(true);

        if (shoot.CanShoot)
        {
            foreach (var hurtbox in detector.ActiveHurtboxes)
            {
                hurtbox.Damage(shoot.damage);
            }

            shoot.ConfirmShoot();
        }
    }

    private void OnDrawGizmos()
    {
        if (detector.TryGetComponent<SphereCollider>(out var collider))
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(detector.transform.position, collider.radius);
        }
    }
}
