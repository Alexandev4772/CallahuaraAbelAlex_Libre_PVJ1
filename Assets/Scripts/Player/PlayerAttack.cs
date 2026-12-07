using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Datos del jugador")]
    [SerializeField] private PlayerStats stats;

    [Header("Combate y Detección")]
    [SerializeField] private float attackRange = 2.2f;
    [SerializeField] private float attackRadius = 1.2f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Animación")]
    [SerializeField] private Animator animator;

    private float attackTimer;
    private readonly HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
            return;

        if (GameManager.instance != null && GameManager.instance.CurrentState != GameState.Playing)
            return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        HandleAttack();
    }

    private void HandleAttack()
    {
        if (stats == null || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame || attackTimer > 0f)
            return;

        float cooldown = stats.cadencia > 0f ? 1f / stats.cadencia : 1f;
        attackTimer = cooldown;

        if (animator != null)
            animator.SetTrigger(AttackTriggerHash);

        if (!IsInAttackState())
        {
            DealDamageInFront();
        }
    }

    private void DealDamageInFront()
    {
        hitTargets.Clear();
        Vector3 center = transform.position + transform.forward * (attackRange * 0.5f) + Vector3.up * 1.1f;

        Collider[] hits = Physics.OverlapSphere(center, attackRadius, enemyLayer, QueryTriggerInteraction.Collide);
        for (int i = 0; i < hits.Length; i++)
        {
            GameObject target = hits[i].attachedRigidbody != null
                ? hits[i].attachedRigidbody.gameObject
                : hits[i].transform.root.gameObject;

            if (target != gameObject && hitTargets.Add(target))
            {
                HealthSystem.instance?.DealDamage(gameObject, target);
            }
        }
    }

    private bool IsInAttackState()
    {
        if (animator == null) return false;
        var info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName("Attack") || info.IsName("Ataque");
    }

    public void SetStats(PlayerStats newStats)
    {
        stats = newStats;
    }
}