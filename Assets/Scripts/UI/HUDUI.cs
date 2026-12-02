using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDUI : MonoBehaviour
{
    [Header("Resource Texts")]
    public TMP_Text goldText;
    public TMP_Text energyText;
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
            GameManager.Instance.OnEnergyChanged += HandleEnergyChanged;
            GameManager.Instance.OnBaseHealthChanged += HandleBaseHealthChanged;
            GameManager.Instance.OnVictory += HandleVictory;
            GameManager.Instance.OnGameOver += HandleGameOver;

            HandleGoldChanged(GameManager.Instance.playerGold);
            HandleEnergyChanged(GameManager.Instance.playerEnergy);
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
            GameManager.Instance.OnEnergyChanged -= HandleEnergyChanged;
            GameManager.Instance.OnBaseHealthChanged -= HandleBaseHealthChanged;
            GameManager.Instance.OnVictory -= HandleVictory;
            GameManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    private void HandleGoldChanged(int value)
    {
        if (goldText != null) goldText.text = $"Gold: {value}";
    }

    private void HandleEnergyChanged(int value)
    {
        if (energyText != null) energyText.text = $"Energy: {value}";
    }

    private void HandleBaseHealthChanged(int value)
    {
        if (baseHealthText != null) baseHealthText.text = $"HP: {value}";
    }

    private void HandleVictory()
    {
        if (victoryPanel != null) victoryPanel.SetActive(true);
    }

    private void HandleGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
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
            LevelManager.Instance.LoadNextLevel();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }
}
