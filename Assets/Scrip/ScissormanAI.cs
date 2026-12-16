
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

    [Header("Audio Sources")]
    public AudioSource walkingAudio;
    public AudioSource grassAudio;
    public AudioSource scissorsAudio;
    public AudioSource laughAudio;

    [Header("Audio Volume")]
    [Range(0f, 1f)]
    public float walkingVolume = 1f;

    [Range(0f, 1f)]
    public float grassVolume = 1f;

    [Range(0f, 1f)]
    public float scissorsVolume = 1f;

    [Range(0f, 1f)]
    public float laughVolume = 1f;

    [Header("Audio Speed")]
    public float walkingPitch = 1f;
    public float runningPitch = 1.5f;

    [Header("Scissors Timing")]
    public float minScissorsTime = 2f;
    public float maxScissorsTime = 5f;

    [Header("Laughter Timing")]
    public float minLaughTime = 15f;
    public float maxLaughTime = 30f;

    private float scissorsTimer;
    private float laughTimer;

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

        scissorsTimer = Random.Range(
            minScissorsTime, maxScissorsTime
        );

        laughTimer = Random.Range(
            minLaughTime, maxLaughTime
        );

        if (agent.isOnNavMesh)
            FindPatrolPoint();
    }

    void Update()
    {
        if (hasKilledPlayer ||
            player == null ||
            !agent.isOnNavMesh ||
            Time.timeScale == 0f)
        {
            StopAllAudio();
            return;
        }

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

        UpdateEnemyAudio();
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

        StopAllAudio();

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

            PlayLaugh();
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

    // ENEMY AUDIO

    void UpdateEnemyAudio()
    {
        bool isMoving =
            !agent.isStopped &&
            agent.velocity.sqrMagnitude > 0.01f;

        bool isRunning =
            animator.GetBool("IsRunning");

        float currentPitch = isRunning
            ? runningPitch
            : walkingPitch;

        if (isMoving)
        {
            PlayMovementAudio(
                walkingAudio,
                walkingVolume,
                currentPitch
            );

            PlayMovementAudio(
                grassAudio,
                grassVolume,
                currentPitch
            );

            scissorsTimer -= Time.deltaTime;

            if (scissorsTimer <= 0f)
            {
                if (scissorsAudio != null &&
                    scissorsAudio.clip != null &&
                    !scissorsAudio.isPlaying)
                {
                    scissorsAudio.loop = false;
                    scissorsAudio.volume = scissorsVolume;
                    scissorsAudio.pitch =
                        isRunning ? 1.2f : 1f;

                    scissorsAudio.Play();
                }

                scissorsTimer = Random.Range(
                    minScissorsTime,
                    maxScissorsTime
                );
            }
        }
        else
        {
            StopAudio(walkingAudio);
            StopAudio(grassAudio);
            StopAudio(scissorsAudio);
        }

        laughTimer -= Time.deltaTime;

        if (laughTimer <= 0f)
        {
            PlayLaugh();
        }
    }

    void PlayMovementAudio(
        AudioSource source,
        float volume,
        float pitch)
    {
        if (source == null || source.clip == null)
            return;

        source.loop = true;
        source.volume = volume;
        source.pitch = pitch;

        if (!source.isPlaying)
            source.Play();
    }

    void PlayLaugh()
    {
        if (laughAudio != null &&
            laughAudio.clip != null &&
            !laughAudio.isPlaying)
        {
            laughAudio.loop = false;
            laughAudio.volume = laughVolume;
            laughAudio.pitch = 1f;

            laughAudio.Play();
        }

        laughTimer = Random.Range(
            minLaughTime,
            maxLaughTime
        );
    }

    void StopAudio(AudioSource source)
    {
        if (source != null && source.isPlaying)
            source.Stop();
    }

    void StopAllAudio()
    {
        StopAudio(walkingAudio);
        StopAudio(grassAudio);
        StopAudio(scissorsAudio);
        StopAudio(laughAudio);
    }

    void OnDisable()
    {
        StopAllAudio();
    }
}
