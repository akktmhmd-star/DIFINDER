using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveUI : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public TMP_Text waveText;
    public Button nextWaveButton;
    public TMP_Text nextWaveButtonText;

    private void OnEnable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStateChanged += HandleWaveStateChanged;
            HandleWaveStateChanged(waveManager.CurrentWaveNumber, waveManager.TotalWaves, waveManager.IsSpawning);
        }

        if (nextWaveButton != null)
        {
            nextWaveButton.onClick.AddListener(HandleNextWaveClicked);
        }
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStateChanged -= HandleWaveStateChanged;
        }

        if (nextWaveButton != null)
        {
            nextWaveButton.onClick.RemoveListener(HandleNextWaveClicked);
        }
    }

    private void HandleNextWaveClicked()
    {
        if (waveManager != null)
        {
            waveManager.StartNextWave();
        }
    }

    private void HandleWaveStateChanged(int currentWave, int totalWaves, bool isSpawning)
    {
        if (waveText != null)
        {
            waveText.text = $"Wave: {currentWave}/{totalWaves}";
        }

        bool hasMoreWaves = currentWave < totalWaves;
        bool gameEnded = GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory);

        if (nextWaveButton != null)
        {
            nextWaveButton.interactable = !isSpawning && hasMoreWaves && !gameEnded;
        }

        if (nextWaveButtonText != null)
        {
            if (isSpawning)
                nextWaveButtonText.text = "Spawning...";
            else if (!hasMoreWaves)
                nextWaveButtonText.text = "All Waves";
            else
                nextWaveButtonText.text = "Next Wave";
        }
    }
}
