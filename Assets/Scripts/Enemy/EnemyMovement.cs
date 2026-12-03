using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    public enum EnemyState { Patrol, Chase, Attack }

    [Header("Datos y detección")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float attackRange = 2f;

    private NavMeshAgent agent;
    private Transform playerTarget;
    private EnemyState currentState = EnemyState.Patrol;
    private int currentHealth;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        currentHealth = stats.vidaMaximaEnemigo;

        if (agent != null)
        {
            agent.speed = stats.velocidadEnemigo;
        }
    }

    private void Update()
    {
        DetectPlayer();

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (agent != null) agent.isStopped = true;
                break;

            case EnemyState.Chase:
                if (playerTarget == null) break;
                if (agent != null)
                {
                    agent.isStopped = false;
                    agent.SetDestination(playerTarget.position);
                }
                else
                {
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        playerTarget.position,
                        stats.velocidadEnemigo * Time.deltaTime
                    );
                }
                break;

            case EnemyState.Attack:
                if (agent != null) agent.isStopped = true;
                // Acá disparás el ataque usando stats.dañoEnemigo (con cooldown/corrutina)
                break;
        }
    }

    private void DetectPlayer()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, stats.deteccionRangoEnemigo, playerLayer);

        if (hits.Length > 0)
        {
            playerTarget = hits[0].transform;
            float distance = Vector3.Distance(transform.position, playerTarget.position);
            currentState = distance <= attackRange ? EnemyState.Attack : EnemyState.Chase;
        }
        else
        {
            playerTarget = null;
            currentState = EnemyState.Patrol;
        }
    }

    private void OnDrawGizmos()
    {
        if (stats == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.deteccionRangoEnemigo);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}