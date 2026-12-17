using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] float range = 2f;
    [SerializeField] float cooldown = 1f;

    float nextAttackTime;

    public virtual bool InRange(Transform target)
    {
        return Vector3.Distance(transform.position, target.position) <= range;
    }

    public void TryAttack(Transform target)
    {
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;
            Attack(target);
        }
    }

    protected abstract void Attack(Transform target);
}