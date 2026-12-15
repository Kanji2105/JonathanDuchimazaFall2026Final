
using UnityEngine;
using UnityEngine.AI;

public class ScissormanAI : MonoBehaviour
{
    [Header("Player Detection")]
    public Transform player;
    public float chaseRange = 15f;
    public float runRange = 7f;

    [Header("Movement")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 5f;

    [Header("Patrolling")]
    public float patrolRadius = 200f;
    public float minIdleTime = 2f;
    public float maxIdleTime = 5f;

    [Header("Player Death")]
    public float killRange = 1f;
    public JumpscareController jumpscareController;

    private NavMeshAgent agent;
    private Animator animator;

    private bool playerDetected = false;
    private bool isWaiting = false;
    private bool hasKilledPlayer = false;

    private float idleTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent.isOnNavMesh)
            FindPatrolPoint();
    }

    void Update()
    {
        if (hasKilledPlayer)
            return;

        if (player == null || !agent.isOnNavMesh)
            return;

        if (Time.timeScale == 0f)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // PLAYER DEATH
        if (distance <= killRange)
        {
            KillPlayer();
            return;
        }

        if (distance <= chaseRange)
        {
            ChasePlayer(distance);
        }
        else
        {
            if (playerDetected)
            {
                playerDetected = false;
                isWaiting = false;
                FindPatrolPoint();
            }

            Patrol();
        }
    }

    void KillPlayer()
    {
        if (hasKilledPlayer)
            return;

        hasKilledPlayer = true;

        agent.isStopped = true;
        agent.ResetPath();

        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);

        if (jumpscareController != null)
        {
            jumpscareController.PlayJumpscare();
        }
        else
        {
            Debug.LogError(
                "JumpscareController is not assigned!"
            );
        }
    }

    void ChasePlayer(float distance)
    {
        if (!playerDetected)
        {
            playerDetected = true;
            isWaiting = false;
            animator.SetTrigger("Seeplayer");
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);

        if (distance <= runRange)
        {
            agent.speed = runSpeed;

            animator.SetBool("IsRunning", true);
            animator.SetBool("IsWalking", false);
        }
        else
        {
            agent.speed = walkSpeed;

            animator.SetBool("IsRunning", false);
            animator.SetBool("IsWalking", true);
        }
    }

    void Patrol()
    {
        agent.speed = walkSpeed;
        animator.SetBool("IsRunning", false);

        if (isWaiting)
        {
            idleTimer -= Time.deltaTime;

            if (idleTimer <= 0f)
                FindPatrolPoint();

            return;
        }

        if (!agent.pathPending &&
            (!agent.hasPath ||
            agent.remainingDistance <=
            agent.stoppingDistance + 0.2f))
        {
            StartIdle();
        }
    }

    void FindPatrolPoint()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 randomPoint =
                Random.insideUnitCircle * patrolRadius;

            Vector3 randomPosition =
                transform.position +
                new Vector3(
                    randomPoint.x,
                    0f,
                    randomPoint.y
                );

            if (NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                5f,
                agent.areaMask))
            {
                NavMeshPath path = new NavMeshPath();

                if (agent.CalculatePath(hit.position, path)
                    && path.status ==
                    NavMeshPathStatus.PathComplete)
                {
                    isWaiting = false;
                    agent.isStopped = false;
                    agent.speed = walkSpeed;

                    agent.SetPath(path);

                    animator.SetBool("IsWalking", true);
                    animator.SetBool("IsRunning", false);

                    return;
                }
            }
        }

        StartIdle();
    }

    void StartIdle()
    {
        isWaiting = true;

        agent.isStopped = true;
        agent.ResetPath();

        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);

        idleTimer = Random.Range(
            minIdleTime,
            maxIdleTime
        );
    }
}
