using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs y Referencias")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Terrain targetTerrain;
    [SerializeField] private Transform playerTransform;

    [Header("Spawn y Límites")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 10;
    [SerializeField] private int maxPositionAttempts = 30;

    [Header("Área de Terreno (250x250 en 0,0,0)")]
    [SerializeField] private float areaSize = 250f;
    [SerializeField] private float maxTerrainHeight = 1f;
    [SerializeField] private float minPlayerDistance = 10f;

    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private Coroutine spawnRoutine;
    private bool spawningFinished;

    public int MaxEnemies => maxEnemies;
    public int TotalSpawnedCount => spawnedEnemies.Count;
    public bool IsSpawningFinished => spawningFinished;

    private void Awake()
    {
        if (targetTerrain == null)
            targetTerrain = Terrain.activeTerrain;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                playerTransform = playerObj.transform;
        }
    }

    private void OnEnable()
    {
        if (HealthSystem.instance != null)
            HealthSystem.instance.OnEntityDied += HandleEntityDied;
    }

    private void OnDisable()
    {
        if (HealthSystem.instance != null)
            HealthSystem.instance.OnEntityDied -= HandleEntityDied;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private void Start()
    {
        if (HealthSystem.instance != null)
        {
            HealthSystem.instance.OnEntityDied -= HandleEntityDied;
            HealthSystem.instance.OnEntityDied += HandleEntityDied;
        }

        GameManager.instance?.RegisterEnemySpawner(this);
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (spawnedEnemies.Count < maxEnemies)
        {
            if (GameManager.instance == null || GameManager.instance.CurrentState == GameState.Playing)
            {
                if (TryGetValidSpawnPosition(out Vector3 spawnPos))
                {
                    SpawnEnemyAt(spawnPos);
                }
            }

            yield return new WaitForSeconds(Mathf.Max(0.1f, spawnInterval));
        }

        spawningFinished = true;
        spawnRoutine = null;
        GameManager.instance?.SetEnemyArray(spawnedEnemies.ToArray(), true);
    }

    private bool TryGetValidSpawnPosition(out Vector3 result)
    {
        float halfSize = areaSize * 0.5f;
        float minDistSqr = minPlayerDistance * minPlayerDistance;

        for (int i = 0; i < maxPositionAttempts; i++)
        {
            float x = Random.Range(-halfSize, halfSize);
            float z = Random.Range(-halfSize, halfSize);

            if (!TrySampleGroundHeight(x, z, out float groundY))
                continue;

            if (groundY > maxTerrainHeight)
                continue;

            Vector3 candidate = new Vector3(x, groundY, z);

            if (playerTransform != null)
            {
                Vector3 diff = candidate - playerTransform.position;
                diff.y = 0f;
                if (diff.sqrMagnitude <= minDistSqr)
                    continue;
            }

            result = candidate;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    private bool TrySampleGroundHeight(float x, float z, out float height)
    {
        if (targetTerrain != null)
        {
            height = targetTerrain.SampleHeight(new Vector3(x, 0f, z)) + targetTerrain.transform.position.y;
            return true;
        }

        Vector3 rayOrigin = new Vector3(x, 100f, z);
        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 250f))
        {
            height = hit.point.y;
            return true;
        }

        height = 0f;
        return false;
    }

    private void SpawnEnemyAt(Vector3 position)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            return;

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null)
            return;

        Quaternion rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        GameObject enemy = Instantiate(prefab, position, rot);
        spawnedEnemies.Add(enemy);

        GameManager.instance?.SetEnemyArray(spawnedEnemies.ToArray(), spawningFinished);
    }

    private void HandleEntityDied(GameObject entity, bool isPlayer)
    {
        if (isPlayer || entity == null)
            return;

        if (spawnedEnemies.Contains(entity))
        {
            GameManager.instance?.NotifyEnemyEliminated(entity, spawnedEnemies.ToArray());
        }
    }

    public int GetAliveEnemiesCount()
    {
        int alive = 0;
        for (int i = 0; i < spawnedEnemies.Count; i++)
        {
            GameObject enemy = spawnedEnemies[i];
            if (enemy != null && enemy.activeInHierarchy)
            {
                bool deadInSystem = HealthSystem.instance != null && HealthSystem.instance.IsDead(enemy);
                if (!deadInSystem)
                    alive++;
            }
        }
        return alive;
    }
}