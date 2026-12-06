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

    public event Action<GameState> OnStateChanged;

    public GameState CurrentState { get; private set; }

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
        SetState(GameState.Start);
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

    public void StartGameplay()
    {
        SetState(GameState.Playing);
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
        Debug.Log($"Estado actual: {CurrentState}");

        switch (CurrentState)
        {
            case GameState.Start:
                Time.timeScale = 1f;
                SetCursorState(unlocked: true);
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                SetCursorState(unlocked: false);
                break;

            case GameState.Paused:
            case GameState.Victory:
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
