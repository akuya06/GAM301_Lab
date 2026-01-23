using UnityEngine;
using System.Collections;

public class PatrolEnemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float stoppingDistance = 0.1f;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float detectionAngle = 60f;
    
    private Transform player;
    private Animator animator;
    private int currentPointIndex = 0;
    private Coroutine patrolCoroutine;
    private bool isPatrolling = true;
    private bool isChasing = false;
    private float currentSpeed;

    void Start()
    {
        // Find player
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        // Get animator
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("PatrolEnemy: No patrol points assigned!", gameObject);
            enabled = false;
            return;
        }

        transform.position = patrolPoints[0].position;
        currentSpeed = patrolSpeed;
        StartPatrol();
    }

    void Update()
    {
        // Check if player is visible
        if (player != null && CanSeePlayer())
        {
            if (!isChasing)
            {
                StartChase();
            }
        }
        else if (isChasing)
        {
            StopChase();
        }

        // Update animation based on movement state
        if (animator != null)
        {
            if (isChasing)
            {
                animator.SetBool("Walk_Anim", true);
                animator.SetFloat("Speed", 1f);
            }
            else if (isPatrolling)
            {
                animator.SetBool("Walk_Anim", true);
                animator.SetFloat("Speed", 0.5f);
            }
            else
            {
                animator.SetBool("Walk_Anim", false);
                animator.SetFloat("Speed", 0f);
            }
        }
    }

    bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // Check distance
        if (distToPlayer > detectionRange)
            return false;

        // Check angle
        if (Vector3.Angle(transform.forward, dirToPlayer) > detectionAngle)
            return false;

        // Check line of sight
        if (Physics.Raycast(transform.position, dirToPlayer, distToPlayer))
        {
            return true;
        }

        return false;
    }

    void StartChase()
    {
        isChasing = true;
        isPatrolling = false;
        StopPatrol();
        currentSpeed = chaseSpeed;
    }

    void StopChase()
    {
        isChasing = false;
        currentSpeed = patrolSpeed;
        StartPatrol();
    }

    public void StartPatrol()
    {
        if (isPatrolling)
            return;

        isPatrolling = true;
        patrolCoroutine = StartCoroutine(MoveToNextPoint());
    }

    public void StopPatrol()
    {
        if (!isPatrolling)
            return;

        isPatrolling = false;
        if (patrolCoroutine != null)
        {
            StopCoroutine(patrolCoroutine);
            patrolCoroutine = null;
        }
    }

    private IEnumerator MoveToNextPoint()
    {
        while (isPatrolling)
        {
            if (patrolPoints.Length == 0)
                break;

            Transform targetPoint = patrolPoints[currentPointIndex];
            
            // Move towards target point
            while (isPatrolling && Vector3.Distance(transform.position, targetPoint.position) > stoppingDistance)
            {
                // Look at target
                Vector3 dirToTarget = (targetPoint.position - transform.position).normalized;
                if (dirToTarget != Vector3.zero)
                {
                    transform.rotation = Quaternion.Lerp(transform.rotation, 
                        Quaternion.LookRotation(dirToTarget), Time.deltaTime * 5f);
                }

                transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, currentSpeed * Time.deltaTime);
                yield return null;
            }

            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
            yield return null;
        }
    }

    void LateUpdate()
    {
        if (isChasing && player != null)
        {
            // Chase the player
            Vector3 dirToPlayer = (player.position - transform.position).normalized;
            if (dirToPlayer != Vector3.zero)
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, 
                    Quaternion.LookRotation(dirToPlayer), Time.deltaTime * 8f);
            }

            transform.position = Vector3.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);
        }
    }

    void OnDisable()
    {
        StopPatrol();
    }

    void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Draw detection cone
        Gizmos.color = Color.red;
        Vector3 forward = transform.forward * detectionRange;
        Gizmos.DrawLine(transform.position, transform.position + forward);
    }
}
