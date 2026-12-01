using System;
using UnityEngine;

public abstract class HeroController : MonoBehaviour
{
    [Header("Hero Identity & Movement")]
    public string heroName = "Hero";
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;
    public float stopDistance = 0.2f;

    [Header("Skill Cooldowns (Seconds)")]
    public float skill1Cooldown = 6f;
    public float skill2Cooldown = 10f;
    public float skill3Cooldown = 16f;

    protected float skill1Timer;
    protected float skill2Timer;
    protected float skill3Timer;

    private Vector3 targetPosition;
    private bool hasMoveTarget;

    public event Action<int, float, float> OnSkillCooldownUpdated;

    public float HeroPowerMultiplier
    {
        get
        {
            if (ResearchManager.Instance != null)
            {
                return ResearchManager.Instance.GetMultiplier(ResearchType.HeroSkillBoost);
            }
            return 1f;
        }
    }

    protected virtual void Awake()
    {
        targetPosition = transform.position;
    }

    protected virtual void Update()
    {
        UpdateCooldowns();
        HandleMovement();
    }

    public void MoveTo(Vector3 destination)
    {
        targetPosition = new Vector3(destination.x, transform.position.y, destination.z);
        hasMoveTarget = true;
    }

    public bool CanUseSkill(int skillIndex)
    {
        switch (skillIndex)
        {
            case 1: return skill1Timer <= 0f;
            case 2: return skill2Timer <= 0f;
            case 3: return skill3Timer <= 0f;
            default: return false;
        }
    }

    public float GetSkillRemainingCooldown(int skillIndex)
    {
        switch (skillIndex)
        {
            case 1: return Mathf.Max(0f, skill1Timer);
            case 2: return Mathf.Max(0f, skill2Timer);
            case 3: return Mathf.Max(0f, skill3Timer);
            default: return 0f;
        }
    }

    public float GetSkillTotalCooldown(int skillIndex)
    {
        switch (skillIndex)
        {
            case 1: return skill1Cooldown;
            case 2: return skill2Cooldown;
            case 3: return skill3Cooldown;
            default: return 1f;
        }
    }

    public void ActivateSkill(int skillIndex, Vector3 worldPoint)
    {
        if (!CanUseSkill(skillIndex)) return;

        bool executed = false;
        switch (skillIndex)
        {
            case 1:
                executed = ExecuteSkill1(worldPoint);
                if (executed) skill1Timer = skill1Cooldown;
                break;
            case 2:
                executed = ExecuteSkill2(worldPoint);
                if (executed) skill2Timer = skill2Cooldown;
                break;
            case 3:
                executed = ExecuteSkill3(worldPoint);
                if (executed) skill3Timer = skill3Cooldown;
                break;
        }

        if (executed)
        {
            OnSkillCooldownUpdated?.Invoke(skillIndex, GetSkillRemainingCooldown(skillIndex), GetSkillTotalCooldown(skillIndex));
        }
    }

    protected abstract bool ExecuteSkill1(Vector3 worldPoint);
    protected abstract bool ExecuteSkill2(Vector3 worldPoint);
    protected abstract bool ExecuteSkill3(Vector3 worldPoint);

    private void UpdateCooldowns()
    {
        if (skill1Timer > 0f)
        {
            skill1Timer = Mathf.Max(0f, skill1Timer - Time.deltaTime);
            OnSkillCooldownUpdated?.Invoke(1, skill1Timer, skill1Cooldown);
        }

        if (skill2Timer > 0f)
        {
            skill2Timer = Mathf.Max(0f, skill2Timer - Time.deltaTime);
            OnSkillCooldownUpdated?.Invoke(2, skill2Timer, skill2Cooldown);
        }

        if (skill3Timer > 0f)
        {
            skill3Timer = Mathf.Max(0f, skill3Timer - Time.deltaTime);
            OnSkillCooldownUpdated?.Invoke(3, skill3Timer, skill3Cooldown);
        }
    }

    private void HandleMovement()
    {
        if (!hasMoveTarget) return;

        Vector3 toTarget = targetPosition - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= stopDistance)
        {
            hasMoveTarget = false;
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
        }
    }
}
