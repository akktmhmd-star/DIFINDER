using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int goldReward = 25;

    private float currentHealth;
    private float slowTimer;
    private float slowFactor = 1f;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float CurrentSlowMultiplier => slowTimer > 0f ? slowFactor : 1f;

    public event Action<EnemyHealth> OnEnemyRemoved;

    private void OnEnable()
    {
        currentHealth = maxHealth;
        slowTimer = 0f;
        slowFactor = 1f;
        isDead = false;
    }

    private void Update()
    {
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                slowTimer = 0f;
                slowFactor = 1f;
            }
        }
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        float clampedSlow = Mathf.Clamp01(slowPercent);
        float factor = 1f - clampedSlow;
        if (factor < slowFactor || slowTimer <= 0f)
        {
            slowFactor = factor;
        }
        slowTimer = Mathf.Max(slowTimer, duration);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            isDead = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddGold(goldReward);
            }

            OnEnemyRemoved?.Invoke(this);
            DespawnSelf();
        }
    }

    public void ReachFortress(int baseDamage)
    {
        if (isDead) return;
        isDead = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeBaseDamage(baseDamage);
        }

        OnEnemyRemoved?.Invoke(this);
        DespawnSelf();
    }

    private void DespawnSelf()
    {
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
