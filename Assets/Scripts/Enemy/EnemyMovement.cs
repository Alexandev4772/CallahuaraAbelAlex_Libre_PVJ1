using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Datos y detección")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private bool destroyOnDeath = false;

    [Header("Animación y Rotación")]
    [SerializeField] private Animator animator;
    [SerializeField] private float rotationSpeed = 25f;

    private NavMeshAgent agent;
    private EnemyAttack enemyAttack;
    private Transform playerTarget;
    private bool isChasing;

    public Transform PlayerTarget => playerTarget;

    private static readonly int IsChasingHash = Animator.StringToHash("IsChasing");

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAttack = GetComponent<EnemyAttack>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (agent != null && stats != null)
            agent.speed = stats.velocidadEnemigo;
    }

    private void Start()
    {
        if (stats != null)
            HealthSystem.instance?.RegisterEnemy(gameObject, stats, destroyOnDeath);
    }

    private void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
            return;

        if (enemyAttack != null && enemyAttack.IsAttackLocked)
        {
            StopAgent();
            SetChasing(false);
            return;
        }

        DetectPlayer();

        if (isChasing && playerTarget != null)
        {
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(playerTarget.position);
            }
            SetChasing(true);
        }
        else
        {
            StopAgent();
            SetChasing(false);
        }
    }

    private void DetectPlayer()
    {
        if (stats == null)
        {
            playerTarget = null;
            isChasing = false;
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, stats.deteccionRangoEnemigo, playerLayer);

        if (hits.Length > 0)
        {
            Transform hitTransform = hits[0].attachedRigidbody != null
                ? hits[0].attachedRigidbody.transform
                : hits[0].transform.root;

            playerTarget = hitTransform;
            float distance = Vector3.Distance(transform.position, playerTarget.position);

            if (distance <= stats.deteccionAtaqueEnemigo)
            {
                isChasing = false;
                StopAgent();
                FaceTarget(playerTarget);
                enemyAttack?.TryAttack(playerTarget.gameObject);
            }
            else
            {
                isChasing = true;
            }
        }
        else
        {
            playerTarget = null;
            isChasing = false;
        }
    }

    private void StopAgent()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    public void FaceTarget(Transform target)
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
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

    private void SetChasing(bool value)
    {
        if (animator != null)
            animator.SetBool(IsChasingHash, value);
    }
}