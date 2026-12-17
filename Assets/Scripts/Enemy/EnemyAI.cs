using UnityEngine;

[RequireComponent(typeof(EnemyMovement), typeof(EnemyAttack))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] float turnSpeed = 8f;
    [SerializeField] int maxHealth = 100;

    int health;

    EnemyMovement movement;
    EnemyAttack attack;
    Transform target;

    void Start()
    {
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();
        target = FindAnyObjectByType<PlayerController>().transform;

        health = maxHealth;
    }

    void Update()
    {
        if (attack.InRange(target))
        {
            movement.Stop();
            FaceTarget();
            attack.TryAttack(target);
        }

        else
        {
            movement.MoveTo(target.position);
        }
    }

    void FaceTarget()
    {
        Vector3 direction = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up);
        Quaternion rotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, turnSpeed * Time.deltaTime);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
            Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}