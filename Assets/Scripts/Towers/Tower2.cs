using UnityEngine;

[RequireComponent(typeof(TowerShoot))]
public class Tower2 : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject muzzleParticlePrefab;

    [SerializeField] private GameObject muzzleObject;

    private TowerShoot shoot;

    private void Awake()
    {
        shoot = GetComponent<TowerShoot>();
    }

    private void Update()
    {
        if (detector.ActiveHurtbox == null)
            return;
        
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
