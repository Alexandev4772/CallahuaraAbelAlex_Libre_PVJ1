using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Start,
    Playing,
    Paused,
    Victory,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Enemigos generados")]
    [SerializeField] private GameObject[] enemyPrefabsArray = Array.Empty<GameObject>();

    public event Action<GameState> OnStateChanged;

    public GameState CurrentState { get; private set; }
    public GameObject[] EnemyPrefabsArray => enemyPrefabsArray;

    private EnemySpawner spawner;
    private bool spawnerFinished;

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

    private void Start()
    {
        bool isFirstLevel = SceneManager.GetActiveScene().name == "Level01";
        SetState(isFirstLevel ? GameState.Start : GameState.Playing);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }
    }

    public void RegisterEnemySpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
        spawnerFinished = false;
    }

    public void SetEnemyArray(GameObject[] enemies, bool isFinished = false)
    {
        enemyPrefabsArray = enemies ?? Array.Empty<GameObject>();
        if (isFinished)
            spawnerFinished = true;

        CheckVictoryCondition();
    }

    public void NotifyEnemyEliminated(GameObject eliminatedEnemy, GameObject[] enemies)
    {
        enemyPrefabsArray = enemies ?? Array.Empty<GameObject>();
        CheckVictoryCondition();
    }

    private void CheckVictoryCondition()
    {
        if (CurrentState != GameState.Playing || !spawnerFinished)
            return;

        int aliveCount = 0;
        for (int i = 0; i < enemyPrefabsArray.Length; i++)
        {
            GameObject enemy = enemyPrefabsArray[i];
            if (enemy != null && enemy.activeInHierarchy)
            {
                bool isDead = HealthSystem.instance != null && HealthSystem.instance.IsDead(enemy);
                if (!isDead)
                    aliveCount++;
            }
        }

        if (aliveCount <= 0)
        {
            TriggerVictory();
        }
    }

    public void TriggerVictory()
    {
        if (CurrentState != GameState.Playing) return;
        SetState(GameState.Victory);
    }

    public void TriggerGameOver()
    {
        if (CurrentState != GameState.Playing) return;
        SetState(GameState.GameOver);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;

        switch (CurrentState)
        {
            case GameState.Start:
                Time.timeScale = 0f;
                SetCursorState(unlocked: true);
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                SetCursorState(unlocked: false);
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                SetCursorState(unlocked: true);
                break;

            case GameState.Victory:
                Time.timeScale = 0f;
                SetCursorState(unlocked: true);
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                SetCursorState(unlocked: true);
                break;
        }

        OnStateChanged?.Invoke(CurrentState);
    }

    private void SetCursorState(bool unlocked)
    {
        Cursor.lockState = unlocked ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = unlocked;
    }
}
