using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDUI : MonoBehaviour
{
    [Header("Resource Texts")]
    public TMP_Text goldText;
    public TMP_Text baseHealthText;

    [Header("End Game Panels")]
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    [Header("Optional Scene Names")]
    public string mainMenuSceneName = "MainMenu";

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGoldChanged += HandleGoldChanged;
            GameManager.Instance.OnBaseHealthChanged += HandleBaseHealthChanged;
            GameManager.Instance.OnVictory += HandleVictory;
            GameManager.Instance.OnGameOver += HandleGameOver;

            HandleGoldChanged(GameManager.Instance.playerGold);
            HandleBaseHealthChanged(GameManager.Instance.baseHealth);
        }

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGoldChanged -= HandleGoldChanged;
            GameManager.Instance.OnBaseHealthChanged -= HandleBaseHealthChanged;
            GameManager.Instance.OnVictory -= HandleVictory;
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    private void HandleGoldChanged(int newGold)
    {
        if (goldText != null)
        {
            goldText.text = $"Gold: {newGold}";
        }
    }

    private void HandleBaseHealthChanged(int newHealth)
    {
        if (baseHealthText != null)
        {
            baseHealthText.text = $"HP: {newHealth}";
        }
    }

    private void HandleVictory()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    private void HandleGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartCurrentLevel()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadNextLevel();
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
