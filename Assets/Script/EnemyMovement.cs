using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] float attackRange = 5f;
    [SerializeField] float sightRange = 20f;
    [SerializeField] float attackCooldown = 3f;

    [Header("Patrol")]
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float patrolWaitTime = 2f;

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;

    [Header("Rotation")]
    [SerializeField] float rotationSpeed = 500f;

    private NavMeshAgent enemyAgent;
    private Transform DronePos;

    private int currentPoint;

    private bool isWaiting;
    private bool isChasing;

    private float nextShootTime;

    void Start()
    {
        enemyAgent = GetComponent<NavMeshAgent>();

        DronePos = GameObject.FindGameObjectWithTag("Player").transform;

        // Let us control enemy rotation manually
        enemyAgent.updateRotation = false;

        Patrol();
    }

    void Update()
    {
        if (DroneHealth.isDead)
        {
            StopAllCoroutines();

            isWaiting = false;
            isChasing = false;

            enemyAgent.isStopped = true;
            enemyAgent.ResetPath();

            return;
        }

        float distanceToPlayer =
            Vector3.Distance(transform.position, DronePos.position);

        // ATTACK
        if (distanceToPlayer <= attackRange)
        {
            if (isChasing || isWaiting)
            {
                StopAllCoroutines();

                isWaiting = false;
                isChasing = false;
            }

            enemyAgent.isStopped = true;

            // Face the player
            Vector3 direction = DronePos.position - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }

            // Continuous shooting using timer
            if (Time.time >= nextShootTime)
            {
                ShootPlayer();

                nextShootTime = Time.time + attackCooldown;
            }
        }

        // CHASE
        else if (distanceToPlayer <= sightRange)
        {
            if (!isChasing)
            {
                StopAllCoroutines();

                isWaiting = false;
                isChasing = true;
            }

            enemyAgent.isStopped = false;

            ChasePlayer();

            RotateTowardsMovement();
        }

        // PATROL
        else
        {
            if (isChasing)
            {
                StopAllCoroutines();

                isChasing = false;
                isWaiting = false;

                currentPoint = 0;

                Patrol();
            }

            if (!isWaiting && !enemyAgent.pathPending &&
                enemyAgent.remainingDistance <= enemyAgent.stoppingDistance + 0.2f)
            {
                StartCoroutine(WaitAtPoint());
            }

            if (!enemyAgent.isStopped)
            {
                RotateTowardsMovement();
            }
        }
    }

    // PATROL MOVEMENT
    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        enemyAgent.isStopped = false;

        enemyAgent.SetDestination(patrolPoints[currentPoint].position);
    }

    IEnumerator WaitAtPoint()
    {
        isWaiting = true;

        enemyAgent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        currentPoint++;

        if (currentPoint >= patrolPoints.Length)
        {
            currentPoint = 0;
        }

        isWaiting = false;

        Patrol();
    }

    // CHASE PLAYER
    void ChasePlayer()
    {
        enemyAgent.SetDestination(DronePos.position);
    }

    // SHOOT PLAYER
    void ShootPlayer()
    {
        Vector3 direction =
            (DronePos.position - firePoint.position).normalized;

        Quaternion bulletRotation =
            Quaternion.LookRotation(direction);

        Instantiate(
            bulletPrefab,
            firePoint.position,
            bulletRotation
        );
    }

    // ROTATE TOWARDS MOVEMENT
    void RotateTowardsMovement()
    {
        Vector3 direction = enemyAgent.steeringTarget - transform.position;

        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}