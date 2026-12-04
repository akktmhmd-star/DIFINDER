using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveUI : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public TMP_Text waveText;
    public TMP_Text enemiesRemainingText;
    public Button nextWaveButton;
    public TMP_Text nextWaveButtonText;

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager != null)
        {
            waveManager.OnWaveProgressChanged += HandleWaveProgressChanged;
            HandleWaveProgressChanged(waveManager.CurrentWave, waveManager.TotalWaves, waveManager.ActiveEnemyCount);
        }

        if (nextWaveButton != null)
            nextWaveButton.onClick.AddListener(HandleNextWaveClicked);
    }

    private void OnDisable()
    {
        if (waveManager != null)
            waveManager.OnWaveProgressChanged -= HandleWaveProgressChanged;

        if (nextWaveButton != null)
            nextWaveButton.onClick.RemoveListener(HandleNextWaveClicked);
    }

    private void HandleNextWaveClicked()
    {
        if (waveManager != null)
            waveManager.StartNextWave();
    }

    private void HandleWaveProgressChanged(int currentWave, int totalWaves, int activeEnemies)
    {
        if (waveText != null)
            waveText.text = $"Wave: {currentWave}/{totalWaves}";

        if (enemiesRemainingText != null)
            enemiesRemainingText.text = $"Enemies: {activeEnemies}";

        bool hasMoreWaves = currentWave < totalWaves;
        bool gameEnded = GameManager.Instance != null &&
                         (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory);
        bool waveRunning = waveManager != null && waveManager.IsWaveActive;

        if (nextWaveButton != null)
            nextWaveButton.interactable = !waveRunning && hasMoreWaves && !gameEnded;

        if (nextWaveButtonText != null)
        {
            if (waveRunning)
                nextWaveButtonText.text = "Wave in progress...";
            else if (!hasMoreWaves)
                nextWaveButtonText.text = "All Waves";
            else
                nextWaveButtonText.text = "Next Wave";
        }
    }
}
