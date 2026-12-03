using System;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Tower Info")]
    public string towerName = "Tower";
    public int baseCost = 100;
    public int maxLevel = 5;

    [Header("Base Stats")]
    public float range = 10f;
    public int damage = 20;
    public float fireRate = 4f;

    [Header("Level Scaling")]
    public float upgradeCostMultiplier = 0.7f;
    public float damageMultiplierPerLevel = 1.45f;
    public float rangeBonusPerLevel = 0.5f;
    public float fireRateBonusPerLevel = 0.35f;

    [Header("Sell Settings")]
    [Range(0.1f, 1f)]
    public float sellRefundRatio = 0.7f;

    public int BuildCost => Mathf.Max(0, baseCost);\n\n    public int CurrentLevel { get; private set; } = 1;
    public int TotalInvested { get; private set; }
    public BuildNode ParentNode { get; private set; }

    public int EffectiveDamage
    {
        get
        {
            float mult = ResearchManager.Instance != null
                ? ResearchManager.Instance.GetMultiplier(ResearchType.DamageBoost)
                : 1f;
            return Mathf.Max(1, Mathf.RoundToInt(damage * mult));
        }
    }

    public float EffectiveRange
    {
        get
        {
            float mult = ResearchManager.Instance != null
                ? ResearchManager.Instance.GetMultiplier(ResearchType.RangeBoost)
                : 1f;
            return Mathf.Max(0.5f, range * mult);
        }
    }

    public float EffectiveFireRate => Mathf.Max(0.05f, fireRate);

    public event Action<Tower> OnTowerUpdated;

    private void Awake()
    {
        if (TotalInvested <= 0)
        {
            TotalInvested = baseCost;
        }
    }

    private void OnEnable()
    {
        if (ResearchManager.Instance != null)
        {
            ResearchManager.Instance.OnResearchUpdated += NotifyUpdated;
        }
        NotifyUpdated();
    }

    private void OnDisable()
    {
        if (ResearchManager.Instance != null)
        {
            ResearchManager.Instance.OnResearchUpdated -= NotifyUpdated;
        }
    }

    public void Initialize(BuildNode node, int initialCost)
    {
        ParentNode = node;
        baseCost = initialCost;
        TotalInvested = initialCost;
        CurrentLevel = 1;
        NotifyUpdated();
    }

    public bool CanUpgrade()
    {
        return CurrentLevel < maxLevel;
    }

    public int GetUpgradeCost()
    {
        if (!CanUpgrade()) return 0;

        float rawCost = baseCost * Mathf.Pow(1f + upgradeCostMultiplier, CurrentLevel - 1);
        return Mathf.Max(10, Mathf.RoundToInt(rawCost / 5f) * 5);
    }

    public int GetSellValue()
    {
        return Mathf.Max(1, Mathf.RoundToInt(TotalInvested * sellRefundRatio));
    }

    public bool TryUpgrade()
    {
        if (!CanUpgrade()) return false;
        if (GameManager.Instance == null) return false;

        int cost = GetUpgradeCost();
        if (!GameManager.Instance.SpendGold(cost))
        {
            Debug.Log("Not enough gold to upgrade tower");
            return false;
        }

        CurrentLevel++;
        TotalInvested = (int)Math.Min(int.MaxValue, (long)TotalInvested + cost);

        damage = Mathf.RoundToInt(damage * damageMultiplierPerLevel);
        range += rangeBonusPerLevel;
        fireRate += fireRateBonusPerLevel;

        NotifyUpdated();
        return true;
    }

    public void SellTower()
    {
        int refund = GetSellValue();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddGold(refund);
        }

        if (ParentNode != null)
        {
            ParentNode.ClearNode();
        }

        if (BuildManager.Instance != null && BuildManager.Instance.SelectedPlacedTower == this)
        {
            BuildManager.Instance.DeselectPlacedTower();
        }

        Destroy(gameObject);
    }

    private void NotifyUpdated()
    {
        OnTowerUpdated?.Invoke(this);
    }
}
