using System;
using System.Collections.Generic;
using UnityEngine;

public enum ResearchType
{
    DamageBoost,
    RangeBoost,
    HeroSkillBoost,
    StartingGoldBoost,
    BaseFortressArmor
}

[Serializable]
public class ResearchNodeConfig
{
    public ResearchType type;
    public string displayName;
    [Min(0)] public int maxLevel = 5;
    [Min(0)] public int basePointCost = 1;
    [Min(0)] public int costStepPerLevel = 1;
    [Min(0f)] public float bonusPerLevel = 0.08f;
}

public class ResearchManager : MonoBehaviour
{
    public static ResearchManager Instance;

    [Header("Research Tree Config")]
    public List<ResearchNodeConfig> researchNodes = new List<ResearchNodeConfig>();

    public event Action OnResearchUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (researchNodes == null)
            researchNodes = new List<ResearchNodeConfig>();

        if (researchNodes.Count == 0)
            InitializeDefaultNodes();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void InitializeDefaultNodes()
    {
        researchNodes = new List<ResearchNodeConfig>
        {
            new ResearchNodeConfig { type = ResearchType.DamageBoost, displayName = "Warhead Damage", maxLevel = 5, basePointCost = 1, costStepPerLevel = 1, bonusPerLevel = 0.08f },
            new ResearchNodeConfig { type = ResearchType.RangeBoost, displayName = "Sensor Range", maxLevel = 5, basePointCost = 1, costStepPerLevel = 1, bonusPerLevel = 0.06f },
            new ResearchNodeConfig { type = ResearchType.HeroSkillBoost, displayName = "Hero Tactics", maxLevel = 5, basePointCost = 1, costStepPerLevel = 1, bonusPerLevel = 0.10f },
            new ResearchNodeConfig { type = ResearchType.StartingGoldBoost, displayName = "Supply Logistics", maxLevel = 5, basePointCost = 1, costStepPerLevel = 1, bonusPerLevel = 0.10f },
            new ResearchNodeConfig { type = ResearchType.BaseFortressArmor, displayName = "Fortress Plating", maxLevel = 5, basePointCost = 1, costStepPerLevel = 1, bonusPerLevel = 0.10f }
        };
    }

    public ResearchNodeConfig GetNodeConfig(ResearchType type)
    {
        if (researchNodes == null)
            return null;

        for (int i = 0; i < researchNodes.Count; i++)
        {
            ResearchNodeConfig config = researchNodes[i];
            if (config != null && config.type == type)
                return config;
        }
        return null;
    }

    public int GetLevel(ResearchType type)
    {
        if (SaveSystem.Instance == null)
            return 0;

        ResearchNodeConfig config = GetNodeConfig(type);
        int savedLevel = SaveSystem.Instance.GetResearchLevel(type);
        return config != null ? Mathf.Clamp(savedLevel, 0, Mathf.Max(0, config.maxLevel)) : 0;
    }

    public int GetUpgradeCost(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null)
            return int.MaxValue;

        long cost = (long)Mathf.Max(0, config.basePointCost) +
                    ((long)GetLevel(type) * Mathf.Max(0, config.costStepPerLevel));
        return (int)Math.Min(int.MaxValue, cost);
    }

    public bool CanUpgrade(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null || SaveSystem.Instance == null ||
            SaveSystem.Instance.CurrentData == null)
            return false;

        int currentLevel = GetLevel(type);
        if (currentLevel >= Mathf.Max(0, config.maxLevel))
            return false;

        int cost = GetUpgradeCost(type);
        return cost >= 0 && SaveSystem.Instance.CurrentData.researchPoints >= cost;
    }

    public bool TryUpgradeResearch(ResearchType type)
    {
        if (!CanUpgrade(type))
            return false;

        int cost = GetUpgradeCost(type);
        int currentLevel = GetLevel(type);

        // Recheck the balance immediately before spending to avoid partial upgrades.
        PlayerSaveData data = SaveSystem.Instance.CurrentData;
        if (data == null || data.researchPoints < cost)
            return false;

        data.researchPoints -= cost;
        SaveSystem.Instance.SetResearchLevel(type, currentLevel + 1);
        OnResearchUpdated?.Invoke();
        return true;
    }

    public void AddResearchPoints(int points)
    {
        if (points <= 0 || SaveSystem.Instance == null ||
            SaveSystem.Instance.CurrentData == null)
            return;

        long updated = (long)SaveSystem.Instance.CurrentData.researchPoints + points;
        SaveSystem.Instance.CurrentData.researchPoints = (int)Math.Min(int.MaxValue, updated);
        SaveSystem.Instance.SaveGame();
        OnResearchUpdated?.Invoke();
    }

    public float GetMultiplier(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null)
            return 1f;

        int level = GetLevel(type);
        float bonus = Mathf.Max(0f, config.bonusPerLevel);
        return Mathf.Max(1f, 1f + (level * bonus));
    }
}
