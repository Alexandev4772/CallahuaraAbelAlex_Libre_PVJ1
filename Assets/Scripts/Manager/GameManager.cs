using UnityEngine;
public enum GameState
{
    Start,
    Playing,
    Paused,
    Victory,
    Defeat,
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set;}

    [Header("State Settings")]
    [SerializeField] private GameState currentState;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
