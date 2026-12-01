using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay Resources")]
    public int playerGold = 500;
    public int baseHealth = 20;
    public int targetFrameRate = 60;

    [Header("Game State")]
    public bool IsGameOver { get; private set; }
    public bool IsVictory { get; private set; }

    public event Action<int> OnGoldChanged;
    public event Action<int> OnBaseHealthChanged;
    public event Action OnGameOver;
    public event Action OnVictory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Application.targetFrameRate = targetFrameRate;
    }

    private void Start()
    {
        OnGoldChanged?.Invoke(playerGold);
        OnBaseHealthChanged?.Invoke(baseHealth);
    }

    public bool SpendGold(int amount)
    {
        if (IsGameOver || IsVictory) return false;
        if (amount <= 0) return true;
        if (playerGold < amount) return false;

        playerGold -= amount;
        OnGoldChanged?.Invoke(playerGold);
        return true;
    }

    public void AddGold(int amount)
    {
        if (IsGameOver || IsVictory) return;
        if (amount <= 0) return;

        playerGold += amount;
        OnGoldChanged?.Invoke(playerGold);
    }

    public void DamageBase(int amount)
    {
        if (IsGameOver || IsVictory) return;
        if (amount <= 0) return;

        baseHealth = Mathf.Max(0, baseHealth - amount);
        OnBaseHealthChanged?.Invoke(baseHealth);

        if (baseHealth <= 0)
        {
            IsGameOver = true;
            Debug.Log("GAME OVER");
            OnGameOver?.Invoke();
        }
    }

    public void TriggerVictory()
    {
        if (IsGameOver || IsVictory) return;

        IsVictory = true;
        Debug.Log("VICTORY");

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteCurrentLevel();
        }

        OnVictory?.Invoke();
    }
}
