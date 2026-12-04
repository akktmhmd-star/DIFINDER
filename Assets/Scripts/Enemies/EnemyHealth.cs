using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IPoolable
{
    [Header("Health & Rewards")]
    [Min(1)] public int maxHealth = 100;
    [Min(0)] public int goldReward = 10;
    [Min(0)] public int energyReward = 5;
    [Min(1)] public int baseDamageOnReach = 1;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action<EnemyHealth> OnEnemyDied;

    private int authoredMaxHealth;
    private int authoredGoldReward;
    private int authoredBaseDamage;

    private void Awake()
    {
        authoredMaxHealth = Mathf.Max(1, maxHealth);
        authoredGoldReward = Mathf.Max(0, goldReward);
        authoredBaseDamage = Mathf.Max(1, baseDamageOnReach);
        ResetHealth();
    }

    public void OnSpawned()
    {
        maxHealth = authoredMaxHealth;
        goldReward = authoredGoldReward;
        baseDamageOnReach = authoredBaseDamage;
        ResetHealth();
    }

    public void ApplyCombatProfile(float healthMultiplier, float damageMultiplier, float rewardMultiplier)
    {
        maxHealth = Mathf.Max(1, Mathf.RoundToInt(authoredMaxHealth * Mathf.Max(0.1f, healthMultiplier)));
        goldReward = Mathf.Max(0, Mathf.RoundToInt(authoredGoldReward * Mathf.Max(0f, rewardMultiplier)));
        baseDamageOnReach = Mathf.Max(1, Mathf.RoundToInt(authoredBaseDamage * Mathf.Max(0.1f, damageMultiplier)));
        ResetHealth();
    }

    public void OnDespawned()
    {
        IsDead = true;
    }

    public void ResetHealth(int? overrideMaxHealth = null, int? overrideGoldReward = null)
    {
        if (overrideMaxHealth.HasValue && overrideMaxHealth.Value > 0)
            maxHealth = overrideMaxHealth.Value;

        if (overrideGoldReward.HasValue && overrideGoldReward.Value >= 0)
            goldReward = overrideGoldReward.Value;

        CurrentHealth = Mathf.Max(1, maxHealth);
        IsDead = false;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
            Die(grantGold: true);
    }

    public void Die(bool grantGold)
    {
        if (IsDead) return;
        IsDead = true;

        if (grantGold && GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldReward);
            GameManager.Instance.AddEnergy(energyReward);
        }

        OnEnemyDied?.Invoke(this);

        if (ObjectPool.Instance != null)
            ObjectPool.Instance.Despawn(gameObject);
        else
            Destroy(gameObject);
    }
}
