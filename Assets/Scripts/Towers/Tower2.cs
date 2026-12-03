using UnityEngine;

[RequireComponent(typeof(TowerShoot))]
public class Tower2 : MonoBehaviour
{
    [SerializeField] private HurtboxDetector detector;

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
            detector.ActiveHurtbox.Damage(shoot.damage);
            shoot.ConfirmShoot();
        }
    }
}
