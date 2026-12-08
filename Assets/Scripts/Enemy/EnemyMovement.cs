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

    [Header("Feedback Visual")]
    [SerializeField] private SpriteRenderer alertSpriteRenderer;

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

        SetAlertVisible(false);
    }

    private void Start()
    {
        if (stats != null)
            HealthSystem.instance?.RegisterEnemy(gameObject, stats, destroyOnDeath);
    }

    private void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
        {
            SetAlertVisible(false);
            return;
        }

        if (GameManager.instance != null && GameManager.instance.CurrentState != GameState.Playing)
        {
            StopAgent();
            SetChasing(false);
            SetAlertVisible(false);
            return;
        }

        if (enemyAttack != null && enemyAttack.IsAttackLocked)
        {
            StopAgent();
            SetChasing(false);
            SetAlertVisible(true);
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
            SetAlertVisible(true);
        }
        else
        {
            StopAgent();
            SetChasing(false);
            SetAlertVisible(false);
        }
    }

    private void SetAlertVisible(bool visible)
    {
        if (alertSpriteRenderer != null && alertSpriteRenderer.enabled != visible)
        {
            alertSpriteRenderer.enabled = visible;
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

    private void OnDrawGizmos()
    {
        if (stats == null) return;

        Vector3 origin = transform.position;

        Gizmos.color = new Color(1f, 0.8f, 0f, 0.15f);
        Gizmos.DrawSphere(origin, stats.deteccionRangoEnemigo);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, stats.deteccionRangoEnemigo);

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawSphere(origin, stats.deteccionAtaqueEnemigo);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, stats.deteccionAtaqueEnemigo);

        if (playerTarget != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin, playerTarget.position);
        }

        if (Application.isPlaying && agent != null && agent.hasPath)
        {
            Gizmos.color = Color.green;
            var corners = agent.path.corners;
            for (int i = 0; i < corners.Length - 1; i++)
                Gizmos.DrawLine(corners[i], corners[i + 1]);
        }

        Gizmos.color = Color.white;
        Gizmos.DrawRay(origin + Vector3.up * 0.5f, transform.forward * 2f);
    }
}