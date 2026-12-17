using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] float damage = 10f;
    [SerializeField] float range = 2f;
    [SerializeField] float cooldown = 1f;
    [SerializeField] bool needsLineOfSight;

    float nextAttackTime;

    public bool InRange(Transform target)
    {
        return Vector3.Distance(transform.position, target.position) <= range && (!needsLineOfSight || HasLineOfSight(target));
    }

    public void TryAttack(Transform target)
    {
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;
            // target.GetComponent<Health>().TakeDamage(damage);
        }
    }

    bool HasLineOfSight(Transform target)
    {
        Vector3 eye = transform.position + Vector3.up;
        Vector3 end = target.position + Vector3.up;

        return Physics.Linecast(eye, end, out RaycastHit hit) && hit.transform == target;
    }
}