using UnityEngine;

[RequireComponent(typeof(EnemyMovement), typeof(EnemyAttack))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] float turnSpeed = 8f;

    EnemyMovement movement;
    EnemyAttack attack;
    Transform target;

    void Start()
    {
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();
        target = FindAnyObjectByType<PlayerController>().transform;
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
}