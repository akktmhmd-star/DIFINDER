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
    public int maxLevel = 5;
    public int basePointCost = 1;
    public int costStepPerLevel = 1;
    public float bonusPerLevel = 0.08f; // مثال: +8% لكل مستوى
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

        if (researchNodes.Count == 0)
        {
            InitializeDefaultNodes();
        }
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
        for (int i = 0; i < researchNodes.Count; i++)
        {
            if (researchNodes[i].type == type)
                return researchNodes[i];
        }
        return null;
    }

    public int GetLevel(ResearchType type)
    {
        if (SaveSystem.Instance == null) return 0;
        return SaveSystem.Instance.GetResearchLevel(type);
    }

    public int GetUpgradeCost(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null) return 1;

        int currentLv = GetLevel(type);
        return config.basePointCost + (currentLv * config.costStepPerLevel);
    }

    public bool CanUpgrade(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null || SaveSystem.Instance == null) return false;

        int currentLv = GetLevel(type);
        if (currentLv >= config.maxLevel) return false;

        int cost = GetUpgradeCost(type);
        return SaveSystem.Instance.CurrentData.researchPoints >= cost;
    }

    public bool TryUpgradeResearch(ResearchType type)
    {
        if (!CanUpgrade(type)) return false;

        int cost = GetUpgradeCost(type);
        int currentLv = GetLevel(type);

        SaveSystem.Instance.CurrentData.researchPoints -= cost;
        SaveSystem.Instance.SetResearchLevel(type, currentLv + 1);

        OnResearchUpdated?.Invoke();
        return true;
    }

    public void AddResearchPoints(int points)
    {
        if (points <= 0 || SaveSystem.Instance == null) return;

        SaveSystem.Instance.CurrentData.researchPoints += points;
        SaveSystem.Instance.SaveGame();
        OnResearchUpdated?.Invoke();
    }

    public float GetMultiplier(ResearchType type)
    {
        ResearchNodeConfig config = GetNodeConfig(type);
        if (config == null) return 1f;

        int lv = GetLevel(type);
        return 1f + (lv * config.bonusPerLevel);
    }
}
