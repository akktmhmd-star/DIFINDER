using UnityEngine;

public class ResearchManager : MonoBehaviour
{
    public static ResearchManager Instance { get; private set; }

    [System.Serializable]
    public struct ResearchNodeConfig
    {
        public string nodeId;
        public int maxLevel;
        public int baseCost;
        public int costStep;
    }

    [SerializeField] private ResearchNodeConfig[] nodes =
    {
        new ResearchNodeConfig { nodeId = "DamageBoost", maxLevel = 5, baseCost = 1, costStep = 1 },
        new ResearchNodeConfig { nodeId = "RangeBoost", maxLevel = 5, baseCost = 1, costStep = 1 },
        new ResearchNodeConfig { nodeId = "HeroSkillBoost", maxLevel = 5, baseCost = 1, costStep = 1 },
        new ResearchNodeConfig { nodeId = "StartingGoldBoost", maxLevel = 5, baseCost = 1, costStep = 1 },
        new ResearchNodeConfig { nodeId = "BaseFortressArmor", maxLevel = 5, baseCost = 1, costStep = 1 }
    };

    public int ResearchPoints => SaveSystem.Instance != null ? SaveSystem.Instance.ResearchPoints : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetNodeLevel(string nodeId)
    {
        return SaveSystem.Instance != null ? SaveSystem.Instance.GetResearchLevel(nodeId) : 0;
    }

    public bool IsMaxLevel(string nodeId)
    {
        if (!TryGetConfig(nodeId, out ResearchNodeConfig cfg)) return true;
        return GetNodeLevel(nodeId) >= cfg.maxLevel;
    }

    public int GetUpgradeCost(string nodeId)
    {
        if (!TryGetConfig(nodeId, out ResearchNodeConfig cfg)) return 999;
        int current = GetNodeLevel(nodeId);
        return cfg.baseCost + current * cfg.costStep;
    }

    public bool TryUpgradeNode(string nodeId)
    {
        if (SaveSystem.Instance == null) return false;
        if (!TryGetConfig(nodeId, out ResearchNodeConfig cfg)) return false;

        int current = GetNodeLevel(nodeId);
        if (current >= cfg.maxLevel) return false;

        int cost = GetUpgradeCost(nodeId);
        if (SaveSystem.Instance.ResearchPoints < cost) return false;

        SaveSystem.Instance.SetResearchPoints(SaveSystem.Instance.ResearchPoints - cost);
        SaveSystem.Instance.SetResearchLevel(nodeId, current + 1);
        return true;
    }

    public void AddResearchPoints(int points)
    {
        if (points <= 0 || SaveSystem.Instance == null) return;
        SaveSystem.Instance.SetResearchPoints(SaveSystem.Instance.ResearchPoints + points);
    }

    public float GetDamageMultiplier() => 1f + GetNodeLevel("DamageBoost") * 0.10f;
    public float GetRangeMultiplier() => 1f + GetNodeLevel("RangeBoost") * 0.08f;
    public float GetHeroSkillMultiplier() => 1f + GetNodeLevel("HeroSkillBoost") * 0.12f;
    public int GetStartingGoldBonus() => GetNodeLevel("StartingGoldBoost") * 50;
    public int GetBaseArmorBonus() => GetNodeLevel("BaseFortressArmor") * 20;

    private bool TryGetConfig(string nodeId, out ResearchNodeConfig config)
    {
        if (nodes != null)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].nodeId == nodeId)
                {
                    config = nodes[i];
                    return true;
                }
            }
        }
        config = default;
        return false;
    }
}
