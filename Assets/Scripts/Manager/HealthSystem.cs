using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public static HealthSystem instance { get; private set; }

    [System.Serializable]
    private class EntityHealthData
    {
        public GameObject target;
        public bool isPlayer;
        public bool destroyOnDeath;
        public int maxHealth;
        public int currentHealth;
        public float attackDamage;
        public ActualStats actualStatsSync;
        public bool IsDead => currentHealth <= 0;
    }

    private readonly Dictionary<GameObject, EntityHealthData> entities = new Dictionary<GameObject, EntityHealthData>();
    private GameObject playerObject;

    public event Action<int, int> OnPlayerHealthChanged;
    public event Action<GameObject, int, int> OnEntityHealthChanged;
    public event Action<GameObject, bool> OnEntityDied; // (objeto, esJugador)

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void RegisterPlayer(GameObject player, PlayerStats stats, ActualStats actualStats = null)
    {
        if (player == null || stats == null) return;

        playerObject = player;
        var data = new EntityHealthData
        {
            target = player,
            isPlayer = true,
            destroyOnDeath = false,
            maxHealth = Mathf.Max(1, stats.vidaMaxima),
            currentHealth = Mathf.Max(1, stats.vidaMaxima),
            attackDamage = Mathf.Max(0f, stats.daño),
            actualStatsSync = actualStats
        };

        entities[player] = data;
        SyncPlayerActualStats(data);
        OnPlayerHealthChanged?.Invoke(data.currentHealth, data.maxHealth);
        OnEntityHealthChanged?.Invoke(player, data.currentHealth, data.maxHealth);
    }

    public void RegisterEnemy(GameObject enemy, EnemyStats stats, bool destroyOnDeath = false)
    {
        if (enemy == null || stats == null) return;

        var data = new EntityHealthData
        {
            target = enemy,
            isPlayer = false,
            destroyOnDeath = destroyOnDeath,
            maxHealth = Mathf.Max(1, stats.vidaMaximaEnemigo),
            currentHealth = Mathf.Max(1, stats.vidaMaximaEnemigo),
            attackDamage = Mathf.Max(0f, stats.dañoEnemigo)
        };

        entities[enemy] = data;
        OnEntityHealthChanged?.Invoke(enemy, data.currentHealth, data.maxHealth);
    }

    public void UnregisterEntity(GameObject entity)
    {
        if (entity == null) return;
        entities.Remove(entity);
        if (entity == playerObject) playerObject = null;
    }

    public void TakeDamage(GameObject target, int amount)
    {
        if (target == null || amount <= 0) return;
        if (!entities.TryGetValue(target, out var data) || data.IsDead) return;

        int previousHealth = data.currentHealth;
        data.currentHealth = Mathf.Max(0, data.currentHealth - amount);
        int appliedChange = data.currentHealth - previousHealth;

        if (appliedChange != 0)
        {
            Debug.Log($"[HealthSystem.TakeDamage] Objeto: {target.name} | Cantidad recibida: {appliedChange} | Vida actual: {data.currentHealth} | Frame: {Time.frameCount} | t={Time.time:F2}\n{Environment.StackTrace}");
        }

        if (data.isPlayer)
        {
            SyncPlayerActualStats(data);
            OnPlayerHealthChanged?.Invoke(data.currentHealth, data.maxHealth);
        }

        OnEntityHealthChanged?.Invoke(target, data.currentHealth, data.maxHealth);

        if (data.IsDead)
        {
            HandleDeath(data);
        }
    }

    public void Heal(GameObject target, int amount)
    {
        if (target == null || amount <= 0) return;
        if (!entities.TryGetValue(target, out var data) || data.IsDead) return;

        int previousHealth = data.currentHealth;
        data.currentHealth = Mathf.Min(data.maxHealth, data.currentHealth + amount);
        int appliedChange = data.currentHealth - previousHealth;

        if (appliedChange != 0)
        {
            Debug.Log($"[HealthSystem.Heal] Objeto: {target.name} | Cantidad recibida: +{appliedChange} | Vida actual: {data.currentHealth} | Frame: {Time.frameCount} | t={Time.time:F2}");
        }

        if (data.isPlayer)
        {
            SyncPlayerActualStats(data);
            OnPlayerHealthChanged?.Invoke(data.currentHealth, data.maxHealth);
        }

        OnEntityHealthChanged?.Invoke(target, data.currentHealth, data.maxHealth);
    }

    public void DealDamage(GameObject attacker, GameObject target)
    {
        if (attacker == null || target == null) return;
        if (!entities.TryGetValue(attacker, out var attackerData) || attackerData.IsDead) return;

        int damage = Mathf.RoundToInt(attackerData.attackDamage);
        TakeDamage(target, damage);
    }

    public bool IsDead(GameObject target)
    {
        if (target == null) return true;
        return !entities.TryGetValue(target, out var data) || data.IsDead;
    }

    private void SyncPlayerActualStats(EntityHealthData data)
    {
        if (data.actualStatsSync != null)
        {
            data.actualStatsSync.vidaActual = data.currentHealth;
        }
    }

    private void HandleDeath(EntityHealthData data)
    {
        OnEntityDied?.Invoke(data.target, data.isPlayer);
        entities.Remove(data.target);

        if (data.isPlayer)
        {
            playerObject = null;
            GameManager.instance?.TriggerGameOver();
        }
        else if (data.destroyOnDeath)
        {
            Destroy(data.target);
        }
        else
        {
            data.target.SetActive(false);
        }
    }
}
