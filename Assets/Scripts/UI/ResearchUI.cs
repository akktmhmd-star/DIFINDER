using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResearchUI : MonoBehaviour
{
    [Header("Points Display")]
    public TMP_Text researchPointsText;

    [Header("Damage Boost")]
    public Button damageUpgradeButton;
    public TMP_Text damageInfoText;

    [Header("Range Boost")]
    public Button rangeUpgradeButton;
    public TMP_Text rangeInfoText;

    [Header("Hero Skill Boost")]
    public Button heroSkillUpgradeButton;
    public TMP_Text heroSkillInfoText;

    [Header("Starting Gold Boost")]
    public Button startingGoldUpgradeButton;
    public TMP_Text startingGoldInfoText;

    [Header("Base Fortress Armor")]
    public Button baseArmorUpgradeButton;
    public TMP_Text baseArmorInfoText;

    private void OnEnable()
    {
        BindButtons();

        if (ResearchManager.Instance != null)
        {
            ResearchManager.Instance.OnResearchUpdated += RefreshUI;
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        if (ResearchManager.Instance != null)
        {
            ResearchManager.Instance.OnResearchUpdated -= RefreshUI;
        }
    }

    private void BindButtons()
    {
        BindSingleButton(damageUpgradeButton, ResearchType.DamageBoost);
        BindSingleButton(rangeUpgradeButton, ResearchType.RangeBoost);
        BindSingleButton(heroSkillUpgradeButton, ResearchType.HeroSkillBoost);
        BindSingleButton(startingGoldUpgradeButton, ResearchType.StartingGoldBoost);
        BindSingleButton(baseArmorUpgradeButton, ResearchType.BaseFortressArmor);
    }

    private void BindSingleButton(Button button, ResearchType type)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            if (ResearchManager.Instance != null)
            {
                ResearchManager.Instance.TryUpgradeResearch(type);
            }
        });
    }

    public void RefreshUI()
    {
        int points = SaveSystem.Instance != null
            ? SaveSystem.Instance.CurrentData.researchPoints
            : 0;

        if (researchPointsText != null)
        {
            researchPointsText.text = $"Research Points: {points}";
        }

        UpdateNodeUI(ResearchType.DamageBoost, damageUpgradeButton, damageInfoText, "Damage");
        UpdateNodeUI(ResearchType.RangeBoost, rangeUpgradeButton, rangeInfoText, "Range");
        UpdateNodeUI(ResearchType.HeroSkillBoost, heroSkillUpgradeButton, heroSkillInfoText, "Hero Skills");
        UpdateNodeUI(ResearchType.StartingGoldBoost, startingGoldUpgradeButton, startingGoldInfoText, "Start Gold");
        UpdateNodeUI(ResearchType.BaseFortressArmor, baseArmorUpgradeButton, baseArmorInfoText, "Fortress HP");
    }

    private void UpdateNodeUI(ResearchType type, Button button, TMP_Text label, string title)
    {
        if (ResearchManager.Instance == null)
        {
            if (button != null) button.interactable = false;
            return;
        }

        ResearchNodeConfig config = ResearchManager.Instance.GetNodeConfig(type);
        int level = ResearchManager.Instance.GetLevel(type);
        int maxLevel = config != null ? config.maxLevel : 5;
        int cost = ResearchManager.Instance.GetUpgradeCost(type);
        float mult = ResearchManager.Instance.GetMultiplier(type);

        if (label != null)
        {
            string costPart = level >= maxLevel ? "MAX" : $"{cost} RP";
            label.text = $"{title} Lv.{level}/{maxLevel} ({mult:0.00}x) - {costPart}";
        }

        if (button != null)
        {
            button.interactable = ResearchManager.Instance.CanUpgrade(type);
        }
    }
}
