using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TeslaTower : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;
    [SerializeField] private GameObject vfxRoot;
    [SerializeField] private float vfxScaleSpeed = 40f;

    private Shoot shoot;

    private void Awake()
    {
        shoot = GetComponent<Shoot>();
        vfxRoot.transform.localScale = Vector3.zero;
        vfxRoot.SetActive(true);
    }

    private void Update()
    {
        bool hasTargets = detector.ActiveHurtboxes.Count > 0;

        Vector3 targetScale = hasTargets ? Vector3.one : Vector3.zero;

        vfxRoot.transform.localScale = Vector3.Lerp(
            vfxRoot.transform.localScale,
            targetScale,
            1f - Mathf.Exp(-vfxScaleSpeed * Time.deltaTime)
        );

        if (!hasTargets)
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
