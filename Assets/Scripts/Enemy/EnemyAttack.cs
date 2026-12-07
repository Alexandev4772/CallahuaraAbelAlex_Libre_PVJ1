using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Datos de combate")]
    [SerializeField] private EnemyStats stats;

    [Header("Animación")]
    [SerializeField] private Animator animator;
    [SerializeField] private float attackAnimDuration = 0.8f;

    private EnemyMovement enemyMovement;
    private float attackTimer;
    private float attackLockTimer;

    public bool IsAttackLocked => attackLockTimer > 0f;

    private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
            return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if (attackLockTimer > 0f)
            attackLockTimer -= Time.deltaTime;

        if (IsAttackLocked && enemyMovement != null && enemyMovement.PlayerTarget != null)
        {
            enemyMovement.FaceTarget(enemyMovement.PlayerTarget);
        }
    }

    public void TryAttack(GameObject target)
    {
        if (target == null || stats == null || attackTimer > 0f)
            return;

        float cooldown = stats.cadencia > 0f ? 1f / stats.cadencia : 1f;
        attackTimer = cooldown;
        attackLockTimer = Mathf.Max(0.05f, attackAnimDuration);

        if (animator != null)
            animator.SetTrigger(AttackTriggerHash);

        if (!IsInAttackState())
        {
            HealthSystem.instance?.DealDamage(gameObject, target);
        }
    }

    private bool IsInAttackState()
    {
        if (animator == null) return false;
        var info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName("Attack") || info.IsName("Ataque");
    }
}