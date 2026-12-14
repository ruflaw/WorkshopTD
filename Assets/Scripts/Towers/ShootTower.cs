using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class ShootTower : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject muzzleParticlePrefab;
    [SerializeField] private GameObject muzzleObject;

    [Header("Visuals")]
    [SerializeField] private GameObject cannonMeshObject;
    [SerializeField] private float rotationSpeed = 10f;

    private Shoot shoot;

    private void Awake()
    {
        shoot = GetComponent<Shoot>();
    }

    private void Update()
    {
        if (detector.ActiveHurtbox == null) return;

        if (cannonMeshObject != null)
        {
            // Get direction to the enemy in world space
            Vector3 worldDir = cannonMeshObject.transform.position - detector.ActiveHurtbox.transform.position;

            // Project the direction onto the cannon's local horizontal plane (perpendicular to its local Y axis)
            Vector3 flatDir = Vector3.ProjectOnPlane(worldDir, cannonMeshObject.transform.up);

            // Rotate strictly around the local Y axis
            if (flatDir.sqrMagnitude > 0.001f)
            {
                // Find the signed angle around the cannon's local Y axis (transform.up)
                float angle = Vector3.SignedAngle(cannonMeshObject.transform.forward, flatDir, cannonMeshObject.transform.up);

                // Build a target rotation that only spins around local Y
                Quaternion targetRotation = cannonMeshObject.transform.rotation * Quaternion.AngleAxis(angle, Vector3.up);

                // Smoothly rotate
                cannonMeshObject.transform.rotation = Quaternion.Slerp(
                    cannonMeshObject.transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        if (shoot.CanShoot)
        {
            // Projectile
            var inst = Instantiate(projectilePrefab);
            inst.transform.position = muzzleObject.transform.position;
            
            Vector3 direction = (detector.ActiveHurtbox.transform.position - transform.position).normalized;
            Quaternion baseDir = Quaternion.LookRotation(direction);
            inst.transform.rotation = baseDir;

            HomingProjectile proj = inst.GetComponent<HomingProjectile>();
            proj.targetHurtbox = detector.ActiveHurtbox;
            proj.damage = shoot.damage;

            // Muzzle
            var muzzlePartInst = Instantiate(muzzleParticlePrefab);
            muzzlePartInst.transform.position = muzzleObject.transform.position;
            muzzlePartInst.transform.rotation = baseDir;
            Destroy(muzzlePartInst, 2f);

            // Timing
            shoot.ConfirmShoot();
        }
    }
}
