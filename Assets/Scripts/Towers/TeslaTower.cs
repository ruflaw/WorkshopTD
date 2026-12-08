using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TeslaTower : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;

    private Shoot shoot;

    private void Awake()
    {
        shoot = GetComponent<Shoot>();
    }

    private void Update()
    {
        if (detector.ActiveHurtboxes.Count == 0)
            return;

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
