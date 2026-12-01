using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IPoolable
{
    [Header("Health & Rewards")]
    public int maxHealth = 100;
    public int goldReward = 10;
    public int baseDamageOnReach = 1;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action<EnemyHealth> OnEnemyDied;

    private void Awake()
    {
        ResetHealth();
    }

    public void OnSpawned()
    {
        ResetHealth();
    }

    public void OnDespawned()
    {
        IsDead = true;
    }

    public void ResetHealth(int? overrideMaxHealth = null, int? overrideGoldReward = null)
    {
        if (overrideMaxHealth.HasValue && overrideMaxHealth.Value > 0)
        {
            maxHealth = overrideMaxHealth.Value;
        }

        if (overrideGoldReward.HasValue && overrideGoldReward.Value >= 0)
        {
            goldReward = overrideGoldReward.Value;
        }

        CurrentHealth = maxHealth;
        IsDead = false;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
        {
            Die(grantGold: true);
        }
    }

    public void Die(bool grantGold)
    {
        if (IsDead) return;
        IsDead = true;

        if (grantGold && goldReward > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(goldReward);
        }

        OnEnemyDied?.Invoke(this);

        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
