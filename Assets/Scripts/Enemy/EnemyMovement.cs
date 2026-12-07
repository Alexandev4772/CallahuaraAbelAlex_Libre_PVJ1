using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    public enum EnemyState { Patrol, Chase, Attack }

    [Header("Datos y detección")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private bool destroyOnDeath = false;

    [Header("Animación")]
    [SerializeField] private Animator animator;
    [SerializeField] private float attackAnimDuration = 0.8f;

    [Header("Rotación de ataque")]
    [SerializeField] private float rotationSpeed = 25f;

    private NavMeshAgent agent;
    private Transform playerTarget;
    private EnemyState currentState = EnemyState.Patrol;
    private EnemyState previousState;
    private float attackTimer;
    private float attackLockTimer;

    private static readonly int IsChasingHash = Animator.StringToHash("IsChasing");
    private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

    private bool IsAttackLocked => attackLockTimer > 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (agent != null && stats != null)
        {
            agent.speed = stats.velocidadEnemigo;
        }
    }

    private void Start()
    {
        if (stats != null)
        {
            HealthSystem.instance?.RegisterEnemy(gameObject, stats, destroyOnDeath);
        }

        previousState = currentState;
        ApplyStateAnimation(currentState);
    }

    private void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
            return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if (attackLockTimer > 0f)
            attackLockTimer -= Time.deltaTime;

        if (!IsAttackLocked)
        {
            DetectPlayer();
        }
        else
        {
            currentState = EnemyState.Attack;
        }

        if (currentState != previousState)
        {
            ApplyStateAnimation(currentState);
            previousState = currentState;
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
                break;

            case EnemyState.Chase:
                if (playerTarget == null) break;
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.SetDestination(playerTarget.position);
                }
                break;

            case EnemyState.Attack:
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                }
                FaceTarget();
                TryAttackPlayer();
                break;
        }
    }

    private void FaceTarget()
    {
        if (playerTarget == null) return;

        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * 100f * Time.deltaTime
            );
        }
    }

    private void DetectPlayer()
    {
        if (stats == null) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, stats.deteccionRangoEnemigo, playerLayer);

        if (hits.Length > 0)
        {
            Transform hitTransform = hits[0].attachedRigidbody != null
                ? hits[0].attachedRigidbody.transform
                : hits[0].transform.root;

            playerTarget = hitTransform;
            float distance = Vector3.Distance(transform.position, playerTarget.position);
            currentState = distance <= stats.deteccionAtaqueEnemigo ? EnemyState.Attack : EnemyState.Chase;
        }
        else
        {
            playerTarget = null;
            currentState = EnemyState.Patrol;
        }
    }

    private void ApplyStateAnimation(EnemyState state)
    {
        if (animator == null) return;
        animator.SetBool(IsChasingHash, state == EnemyState.Chase);
    }

    private void TryAttackPlayer()
    {
        if (playerTarget == null || stats == null || attackTimer > 0f) return;

        float cooldown = stats.cadencia > 0 ? 1f / stats.cadencia : 1f;
        attackTimer = cooldown;
        attackLockTimer = Mathf.Max(0.05f, attackAnimDuration);

        if (animator != null)
            animator.SetTrigger(AttackTriggerHash);

        HealthSystem.instance?.DealDamage(gameObject, playerTarget.gameObject);
    }

    private void OnDrawGizmos()
    {
        if (stats == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.deteccionRangoEnemigo);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stats.deteccionAtaqueEnemigo);
    }
}