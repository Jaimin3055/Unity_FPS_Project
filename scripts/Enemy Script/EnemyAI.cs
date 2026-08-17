using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, MeleeAttack, RangedAttack }

    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints;
    public EnemyShooting shooting; // optional - drag EnemyShooting here if this enemy has a gun

    [Header("Ranges")]
    public float chaseRange = 8f;
    public float meleeRange = 3f;
    public float rangedRange = 15f;
    public float loseRange = 12f;

    [Header("Search Behaviour")]
    public float searchDuration = 3f;

    [Header("Combat")]
    public float attackDamage = 10f;

    [Header("Movement Speeds")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    [Header("Animation")]
    public Animator animator;

    private const string ANIM_SPEED = "Speed";
    private const string ANIM_ATTACK = "Attack";
    private const string ANIM_IN_COMBAT = "InCombat";
    private const string ANIM_ATTACK_IND = "AttackInd";
    private const string ANIM_IN_RANGED = "InRangedCombat";

    private NavMeshAgent agent;
    private State currentState = State.Patrol;
    private int currentPatrolIndex = 0;
    private Vector3 lastKnownPlayerPos;
    private float searchTimer = 0f;
    private int lastAttackIndex = 0;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        EnemyAlertManager.Instance.Register(this);
    }

    void OnDisable()
    {
        if (_alertManagerExists)
            EnemyAlertManager.Instance.Unregister(this);
    }

    // Avoids creating a new manager just to unregister during scene teardown.
    private static bool _alertManagerExists = true;

    void Start()
    {
        agent.speed = patrolSpeed;
        agent.angularSpeed = 0f;
        agent.updateRotation = false;
        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Patrol: DoPatrol(); break;
            case State.Chase: DoChase(); break;
            case State.MeleeAttack: DoMeleeAttack(); break;
            case State.RangedAttack: DoRangedAttack(); break;
        }
    }

    // ---------------- ALERT SYSTEM ----------------
    // Called by EnemyAlertManager when ANOTHER enemy spots the player.
    // This enemy didn't see the player itself, but starts chasing anyway.
    public void ReceiveAlert(Vector3 alertedPosition)
    {
        if (currentState == State.Patrol)
        {
            lastKnownPlayerPos = alertedPosition;
            ChangeState(State.Chase);
        }
    }

    // True once this enemy is aware of the player in any way (used by
    // the future Respawn System to check "has everyone noticed?").
    public bool IsAlerted()
    {
        return currentState != State.Patrol;
    }

    // ---------------- PATROL ----------------
    void DoPatrol()
    {
        agent.isStopped = false;
        agent.speed = patrolSpeed;
        UpdateSpeedAnim();
        SmoothRotateTowardsMovement();

        if (patrolPoints.Length > 0 && !agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }

        if (DistanceToPlayer() <= chaseRange)
        {
            ChangeState(State.Chase);
        }
    }

    // ---------------- CHASE ----------------
    void DoChase()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        UpdateSpeedAnim();
        SmoothRotateTowardsMovement();
        float dist = DistanceToPlayer();

        if (CanSeePlayer())
        {
            lastKnownPlayerPos = player.position;
            agent.SetDestination(player.position);
            searchTimer = 0f;

            if (dist <= meleeRange)
            {
                ChangeState(State.MeleeAttack);
                return;
            }
            if (shooting != null && dist <= rangedRange)
            {
                ChangeState(State.RangedAttack);
                return;
            }
        }
        else
        {
            agent.SetDestination(lastKnownPlayerPos);

            bool reachedLastKnown = !agent.pathPending && agent.remainingDistance < 0.5f;
            if (reachedLastKnown)
                searchTimer += Time.deltaTime;

            if (searchTimer >= searchDuration || dist > loseRange)
            {
                ChangeState(State.Patrol);
            }
        }
    }

    // ---------------- MELEE ATTACK ----------------
    void DoMeleeAttack()
    {
        agent.isStopped = true;
        agent.SetDestination(transform.position);
        UpdateSpeedAnim();

        FacePlayerInstant();

        float dist = DistanceToPlayer();

        if (dist > chaseRange)
        {
            ChangeState(State.Patrol);
            return;
        }
        if (dist > meleeRange)
        {
            if (shooting != null && dist <= rangedRange && CanSeePlayer())
                ChangeState(State.RangedAttack);
            else
                ChangeState(State.Chase);
        }
    }

    void PerformMeleeAttack()
    {
        lastAttackIndex = (lastAttackIndex == 1) ? 2 : 1;

        if (animator != null)
        {
            animator.SetInteger(ANIM_ATTACK_IND, lastAttackIndex);
            animator.SetTrigger(ANIM_ATTACK);
        }

        Debug.Log($"{name} attacks player with {(lastAttackIndex == 1 ? "left" : "right")} punch for {attackDamage} damage.");
    }

    public void OnPunchEnd()
    {
        if (currentState == State.MeleeAttack && DistanceToPlayer() <= meleeRange)
        {
            PerformMeleeAttack();
        }
    }

    public void OnAttackHit()
    {
        if (player == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null)
            playerHealth = player.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);
        else
            Debug.LogWarning($"{name} tried to damage the player, but no PlayerHealth component was found.");
    }

    // ---------------- RANGED ATTACK ----------------
    void DoRangedAttack()
    {
        agent.isStopped = true;
        agent.SetDestination(transform.position);
        UpdateSpeedAnim();

        FacePlayerInstant();

        float dist = DistanceToPlayer();

        if (dist <= meleeRange)
        {
            ChangeState(State.MeleeAttack);
            return;
        }
        if (dist > rangedRange || !CanSeePlayer())
        {
            ChangeState(State.Chase);
            return;
        }

        if (shooting != null)
            shooting.TickFiring();
    }

    // ---------------- HELPERS ----------------
    void UpdateSpeedAnim()
    {
        if (animator == null) return;
        animator.SetFloat(ANIM_SPEED, agent.velocity.magnitude);
    }

    void SmoothRotateTowardsMovement()
    {
        Vector3 dir = agent.velocity;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 6f);
        }
    }

    void FacePlayerInstant()
    {
        Vector3 dir = (player.position - transform.position);
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    float DistanceToPlayer()
    {
        if (player == null) return Mathf.Infinity;
        return Vector3.Distance(transform.position, player.position);
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;
        float dist = DistanceToPlayer();
        if (dist > chaseRange && dist > rangedRange) return false;

        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 target = player.position + Vector3.up * 0.9f;
        Vector3 dir = (target - origin).normalized;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, dist))
        {
            return hit.transform == player || hit.transform.root == player.transform.root;
        }
        return true;
    }

    void ChangeState(State newState)
    {
        if (currentState == newState) return;
        State previousState = currentState;
        currentState = newState;

        if (newState == State.Chase) searchTimer = 0f;
        if (newState == State.MeleeAttack) PerformMeleeAttack();

        // This enemy just spotted the player ITSELF for the first time
        // (not via an alert from someone else) - tell everyone else.
        if (previousState == State.Patrol && newState == State.Chase)
        {
            EnemyAlertManager.Instance.AlertAll(this, player.position);
        }

        if (animator != null)
        {
            animator.SetBool(ANIM_IN_COMBAT, newState == State.MeleeAttack);
            animator.SetBool(ANIM_IN_RANGED, newState == State.RangedAttack);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangedRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}
