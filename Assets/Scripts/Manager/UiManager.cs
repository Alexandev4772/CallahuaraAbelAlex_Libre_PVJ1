using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject configPanel;

    [Header("HUD")]
    [SerializeField] private Slider healthSlider;

    private void OnEnable()
    {
        if (GameManager.instance != null)
            GameManager.instance.OnStateChanged += HandleGameStateChanged;
        if (HealthSystem.instance != null)
            HealthSystem.instance.OnPlayerHealthChanged += HandlePlayerHealthChanged;
    }

    private void Start()
    {
        // Asegura suscripción si GameManager se inicializó después de OnEnable
        if (GameManager.instance != null)
        {
            GameManager.instance.OnStateChanged -= HandleGameStateChanged;
            GameManager.instance.OnStateChanged += HandleGameStateChanged;
            HandleGameStateChanged(GameManager.instance.CurrentState);
        }
        if (HealthSystem.instance != null)
        {
            HealthSystem.instance.OnPlayerHealthChanged -= HandlePlayerHealthChanged;
            HealthSystem.instance.OnPlayerHealthChanged += HandlePlayerHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (GameManager.instance != null)
            GameManager.instance.OnStateChanged -= HandleGameStateChanged;
        if (HealthSystem.instance != null)
            HealthSystem.instance.OnPlayerHealthChanged -= HandlePlayerHealthChanged;
    }

    private void HandlePlayerHealthChanged(int current, int max)
    {
        if (healthSlider != null && max > 0)
            healthSlider.value = (float)current / max;
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (tutorialPanel != null)
        {
            bool showTutorial = SceneManager.GetActiveScene().name == "Level01" && state == GameState.Start;
            tutorialPanel.SetActive(showTutorial);
        }

        if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing);
        if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
        if (victoryPanel != null) victoryPanel.SetActive(state == GameState.Victory);
        if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (healthSlider != null && maxHealth > 0f)
            healthSlider.value = currentHealth / maxHealth;
    }

    public void OnResumeButton()
    {
        GameManager.instance?.SetState(GameState.Playing);
    }

    public void OnRestartButton()
    {
        GameManager.instance?.RestartLevel();
    }

    public void OnVolverButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void OnConfigButton()
    {
        pausePanel.SetActive(false);
        configPanel.SetActive(true);
    }

    public void OnVolverButton2()
    {
        configPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OnVictoryButton()
    {
        SceneManager.LoadScene("Level02");
    }
}
