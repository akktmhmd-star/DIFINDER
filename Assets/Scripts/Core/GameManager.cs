using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay Resources")]
    public int playerGold = 500;
    public int playerEnergy = 0;
    public int baseHealth = 20;
    public int targetFrameRate = 60;

    private int configuredBaseHealth = 20;
    private int configuredBaseHealthApplied = 20;

    [Header("Game State")]
    public bool IsGameOver { get; private set; }
    public bool IsVictory { get; private set; }

    public event Action<int> OnGoldChanged;
    public event Action<int> OnEnergyChanged;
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
        if (ResearchManager.Instance != null)
            ResearchManager.Instance.OnResearchUpdated += HandleResearchUpdated;

        OnGoldChanged?.Invoke(playerGold);
        OnEnergyChanged?.Invoke(playerEnergy);
        OnBaseHealthChanged?.Invoke(baseHealth);
    }

    private void OnDestroy()
    {
        if (ResearchManager.Instance != null)
            ResearchManager.Instance.OnResearchUpdated -= HandleResearchUpdated;

        if (Instance == this)
            Instance = null;
    }

    private void HandleResearchUpdated()
    {
        float armorMultiplier = ResearchManager.Instance != null
            ? ResearchManager.Instance.GetMultiplier(ResearchType.BaseFortressArmor)
            : 1f;
        int updatedCapacity = ScaleResource(configuredBaseHealth, armorMultiplier, 1, int.MaxValue);
        int bonusCapacity = Mathf.Max(0, updatedCapacity - configuredBaseHealthApplied);
        configuredBaseHealthApplied = updatedCapacity;
        baseHealth = (int)Math.Min(int.MaxValue, (long)baseHealth + bonusCapacity);
        OnBaseHealthChanged?.Invoke(baseHealth);
    }

    public void ConfigureLevel(int startingGold, int startingBaseHealth)
    {
        float goldMultiplier = ResearchManager.Instance != null
            ? ResearchManager.Instance.GetMultiplier(ResearchType.StartingGoldBoost)
            : 1f;
        float armorMultiplier = ResearchManager.Instance != null
            ? ResearchManager.Instance.GetMultiplier(ResearchType.BaseFortressArmor)
            : 1f;

        playerGold = ScaleResource(startingGold, goldMultiplier, 0, int.MaxValue);
        configuredBaseHealth = Mathf.Max(1, startingBaseHealth);
        configuredBaseHealthApplied = ScaleResource(configuredBaseHealth, armorMultiplier, 1, int.MaxValue);
        baseHealth = configuredBaseHealthApplied;
        IsGameOver = false;
        IsVictory = false;

        OnGoldChanged?.Invoke(playerGold);
        OnBaseHealthChanged?.Invoke(baseHealth);
    }

    private static int ScaleResource(int baseValue, float multiplier, int minimum, int maximum)
    {
        if (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            multiplier = 1f;

        double scaled = Math.Max(0, baseValue) * Math.Max(1d, multiplier);
        return (int)Math.Max(minimum, Math.Min(maximum, Math.Round(scaled)));
    }

    public bool SpendGold(int amount)
    {
        if (IsGameOver || IsVictory || amount < 0) return false;
        if (amount == 0) return true;
        if (playerGold < amount) return false;

        playerGold -= amount;
        OnGoldChanged?.Invoke(playerGold);
        return true;
    }

    public void AddGold(int amount)
    {
        if (IsGameOver || IsVictory || amount <= 0) return;
        playerGold = (int)Math.Min(int.MaxValue, (long)playerGold + amount);
        OnGoldChanged?.Invoke(playerGold);
    }

    public bool SpendEnergy(int amount)
    {
        if (IsGameOver || IsVictory || amount < 0 || playerEnergy < amount) return false;
        playerEnergy -= amount;
        OnEnergyChanged?.Invoke(playerEnergy);
        return true;
    }

    public void AddEnergy(int amount)
    {
        if (IsGameOver || IsVictory || amount <= 0) return;
        playerEnergy = (int)Math.Min(int.MaxValue, (long)playerEnergy + amount);
        OnEnergyChanged?.Invoke(playerEnergy);
    }

    public void DamageBase(int amount)
    {
        if (IsGameOver || IsVictory || amount <= 0) return;

        baseHealth = Mathf.Max(0, baseHealth - amount);
        OnBaseHealthChanged?.Invoke(baseHealth);

        if (baseHealth == 0)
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
        CampaignDirector.Instance?.ReportMissionComplete();
        Debug.Log("VICTORY");

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteCurrentLevel();
        }

        OnVictory?.Invoke();
    }
}
