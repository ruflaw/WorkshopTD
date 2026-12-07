using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    internal Hurtbox targetHurtbox = null;
    internal float damage = 0f;
    
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 360f; // Degrees per second

    private void Start()
    {
        
    }

    private void Update()
    {
        if (targetHurtbox == null)
        {
            Destroy(this.gameObject);
            return;
        }

        Vector3 targetPos = targetHurtbox.transform.position;

        // Check if we reached the target
        if (Vector3.Distance(transform.position, targetPos) <= 0.005f)
        {
            targetHurtbox.Damage(damage);
            Destroy(this.gameObject);
            return;
        }

        // Calculate the direction to the target
        Vector3 direction = (targetPos - transform.position).normalized;

        // Rotate smoothly toward the target if the direction isn't zero
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, 
                targetRotation, 
                turnSpeed * Time.deltaTime
            );
        }

        // Move toward the target
        transform.position = Vector3.MoveTowards(
            transform.position, 
            targetPos, 
            moveSpeed * Time.deltaTime
        );
    }
}
