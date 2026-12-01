using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroSkillUI : MonoBehaviour
{
    [Header("Hero Name Label")]
    public TMP_Text heroNameText;

    [Header("Skill 1")]
    public Button skill1Button;
    public TMP_Text skill1CooldownText;
    public GameObject skill1ActiveIndicator;

    [Header("Skill 2")]
    public Button skill2Button;
    public TMP_Text skill2CooldownText;
    public GameObject skill2ActiveIndicator;

    [Header("Skill 3")]
    public Button skill3Button;
    public TMP_Text skill3CooldownText;
    public GameObject skill3ActiveIndicator;

    private HeroController boundHero;

    private void OnEnable()
    {
        if (skill1Button != null)
        {
            skill1Button.onClick.RemoveAllListeners();
            skill1Button.onClick.AddListener(() => TriggerSkillButton(1));
        }

        if (skill2Button != null)
        {
            skill2Button.onClick.RemoveAllListeners();
            skill2Button.onClick.AddListener(() => TriggerSkillButton(2));
        }

        if (skill3Button != null)
        {
            skill3Button.onClick.RemoveAllListeners();
            skill3Button.onClick.AddListener(() => TriggerSkillButton(3));
        }

        if (HeroSpawner.Instance != null)
        {
            HeroSpawner.Instance.OnHeroSpawned += BindHero;
            HeroSpawner.Instance.OnPendingSkillChanged += HandlePendingSkillChanged;
            BindHero(HeroSpawner.Instance.SpawnedHero);
            HandlePendingSkillChanged(HeroSpawner.Instance.PendingSkillIndex);
        }
        else
        {
            RefreshAllSkills();
        }
    }

    private void OnDisable()
    {
        if (HeroSpawner.Instance != null)
        {
            HeroSpawner.Instance.OnHeroSpawned -= BindHero;
            HeroSpawner.Instance.OnPendingSkillChanged -= HandlePendingSkillChanged;
        }
    }

    private void Update()
    {
        RefreshAllSkills();
    }

    public void BindHero(HeroController hero)
    {
        boundHero = hero;

        if (heroNameText != null)
        {
            heroNameText.text = boundHero != null ? boundHero.heroName : "No Hero";
        }

        RefreshAllSkills();
    }

    private void TriggerSkillButton(int skillIndex)
    {
        if (HeroSpawner.Instance != null)
        {
            HeroSpawner.Instance.ArmSkill(skillIndex);
        }
        else if (boundHero != null)
        {
            boundHero.ActivateSkill(skillIndex, boundHero.transform.position + boundHero.transform.forward * 5f);
        }
    }

    private void HandlePendingSkillChanged(int pendingSkill)
    {
        if (skill1ActiveIndicator != null) skill1ActiveIndicator.SetActive(pendingSkill == 1);
        if (skill2ActiveIndicator != null) skill2ActiveIndicator.SetActive(pendingSkill == 2);
        if (skill3ActiveIndicator != null) skill3ActiveIndicator.SetActive(pendingSkill == 3);
    }

    private void RefreshAllSkills()
    {
        UpdateSingleSkillUI(1, skill1Button, skill1CooldownText);
        UpdateSingleSkillUI(2, skill2Button, skill2CooldownText);
        UpdateSingleSkillUI(3, skill3Button, skill3CooldownText);
    }

    private void UpdateSingleSkillUI(int skillIndex, Button button, TMP_Text cooldownLabel)
    {
        if (boundHero == null)
        {
            if (button != null) button.interactable = false;
            if (cooldownLabel != null) cooldownLabel.text = "-";
            return;
        }

        bool canUse = boundHero.CanUseSkill(skillIndex);
        float remaining = boundHero.GetSkillRemainingCooldown(skillIndex);

        if (button != null)
        {
            button.interactable = canUse;
        }

        if (cooldownLabel != null)
        {
            cooldownLabel.text = canUse ? "READY" : $"{remaining:0.0}s";
        }
    }
}
