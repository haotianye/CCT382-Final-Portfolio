
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Alert,
        Investigate,
        Chase,
        Attack
    }

    [Header("References")]
    public Transform player;
    public Transform[] waypoints;

    [Header("Vision Cone")]
    public float visionRange = 15f;
    public float fieldOfView = 120f;

    [Header("AI Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float alertDuration = 0.5f;
    public float investigateDuration = 3f;

    [Header("Attack Settings")]
    public float attackRange = 1.8f;
    public int attackDamage = 20;
    public float attackCooldown = 1f;

    [Header("Materials")]
    public Material patrolMaterial;
    public Material chaseMaterial;
    public Material alertMaterial;
    public Material investigateMaterial;
    public Material attackMaterial;

    [Header("Current State")]
    public AIState state = AIState.Patrol;

    private NavMeshAgent agent;
    private Renderer guardRenderer;
    private PlayerHealth playerHealth;

    private int waypointIndex;
    private float stateTimer;
    private float nextAttackTime;
    private Vector3 lastKnownPosition;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        guardRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        ChangeState(AIState.Patrol);
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        if (playerHealth != null &&
            playerHealth.currentHealth <= 0)
        {
            agent.isStopped = true;
            return;
        }

        bool canSeePlayer = CanSeePlayer();

        float distance = Vector3.Distance(
            transform.position, player.position);

        if (canSeePlayer)
            lastKnownPosition = player.position;

        stateTimer += Time.deltaTime;

        switch (state)
        {
            case AIState.Patrol:

                Patrol();

                if (canSeePlayer)
                    ChangeState(AIState.Alert);

                break;

            case AIState.Alert:

                FacePlayer();

                if (!canSeePlayer)
                    ChangeState(AIState.Investigate);
                else if (stateTimer >= alertDuration)
                    ChangeState(AIState.Chase);

                break;

            case AIState.Investigate:

                agent.SetDestination(lastKnownPosition);

                if (canSeePlayer)
                {
                    ChangeState(AIState.Chase);
                }
                else if (!agent.pathPending &&
                         agent.remainingDistance <= 0.5f)
                {
                    agent.isStopped = true;

                    if (stateTimer >= investigateDuration)
                        ChangeState(AIState.Patrol);
                }

                break;

            case AIState.Chase:

                if (!canSeePlayer)
                {
                    ChangeState(AIState.Investigate);
                }
                else if (distance <= attackRange)
                {
                    ChangeState(AIState.Attack);
                }
                else
                {
                    agent.SetDestination(player.position);
                }

                break;

            case AIState.Attack:

                FacePlayer();

                if (!canSeePlayer)
                {
                    ChangeState(AIState.Investigate);
                }
                else if (distance > attackRange)
                {
                    ChangeState(AIState.Chase);
                }
                else
                {
                    Attack();
                }

                break;
        }
    }

    private void ChangeState(AIState newState)
    {
        state = newState;
        stateTimer = 0f;

        Material selectedMaterial = patrolMaterial;

        if (agent.isOnNavMesh)
            agent.isStopped = false;

        switch (state)
        {
            case AIState.Patrol:
                agent.speed = patrolSpeed;
                agent.stoppingDistance = 0.1f;
                selectedMaterial = patrolMaterial;
                break;

            case AIState.Alert:
                if (agent.isOnNavMesh)
                    agent.isStopped = true;

                selectedMaterial = alertMaterial;
                break;

            case AIState.Investigate:
                agent.speed = patrolSpeed;
                agent.stoppingDistance = 0.1f;
                selectedMaterial = investigateMaterial;
                break;

            case AIState.Chase:
                agent.speed = chaseSpeed;
                agent.stoppingDistance = 1f;
                selectedMaterial = chaseMaterial;
                break;

            case AIState.Attack:
                if (agent.isOnNavMesh)
                    agent.isStopped = true;

                selectedMaterial = attackMaterial;
                break;
        }

        if (guardRenderer != null &&
            selectedMaterial != null)
        {
            guardRenderer.sharedMaterial = selectedMaterial;
        }
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        agent.SetDestination(
            waypoints[waypointIndex].position);

        if (!agent.pathPending &&
            agent.remainingDistance < 0.5f)
        {
            waypointIndex =
                (waypointIndex + 1) % waypoints.Length;
        }
    }

    private void Attack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("Guard attacks player!");
        }
    }

    private void FacePlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 8f);
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 origin = transform.position;
        Vector3 target = player.position + Vector3.up;

        float distance = Vector3.Distance(origin, target);

        if (distance > visionRange)
            return false;

        Vector3 directionToPlayer =
            (target - origin).normalized;

        float angle = Vector3.Angle(
            transform.forward, directionToPlayer);

        if (angle > fieldOfView / 2f)
            return false;

        if (Physics.Raycast(
            origin,
            directionToPlayer,
            out RaycastHit hit,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            if (hit.transform != player &&
                !hit.transform.IsChildOf(player))
            {
                return false;
            }
        }

        return true;
    }
}
