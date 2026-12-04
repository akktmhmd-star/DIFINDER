using UnityEngine;

[RequireComponent(typeof(Tower))]
public class IceTower : MonoBehaviour
{
    [Header("Slow Settings")]
    [Range(0.05f, 0.8f)]
    public float baseSlowPercent = 0.35f;
    public float slowPercentPerLevel = 0.05f;
    public float slowDuration = 1.4f;

    [Header("Optional Frost Pulse")]
    public float pulseInterval = 1.0f;
    public Component frostPulseVfx;

    private Tower tower;
    private float pulseTimer;

    private void Awake()
    {
        tower = GetComponent<Tower>();
    }

    private void OnEnable()
    {
        pulseTimer = 0f;
    }

    private void Update()
    {
        if (tower == null) return;

        pulseTimer += Time.deltaTime;
        float interval = pulseInterval > 0.05f ? pulseInterval : (1f / tower.EffectiveFireRate);

        if (pulseTimer >= interval)
        {
            pulseTimer = 0f;
            ApplyFrostField();
        }
    }

    private void ApplyFrostField()
    {
        float effectiveRange = tower.EffectiveRange;
        float slowFactor = Mathf.Clamp(
            baseSlowPercent + (tower.CurrentLevel - 1) * slowPercentPerLevel,
            0.05f,
            0.8f
        );

        int frostDamage = Mathf.Max(0, Mathf.RoundToInt(tower.EffectiveDamage * 0.25f));
        bool hitAnyEnemy = false;

        Collider[] hits = Physics.OverlapSphere(transform.position, effectiveRange);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null) continue;

            EnemyHealth health = hit.GetComponentInParent<EnemyHealth>();
            if (health == null || health.IsDead || !health.gameObject.activeInHierarchy) continue;

            hitAnyEnemy = true;

            EnemyMovement movement = health.GetComponent<EnemyMovement>();
            if (movement != null)
            {
                movement.ApplySlow(slowFactor, slowDuration);
            }

            if (frostDamage > 0)
            {
                health.TakeDamage(frostDamage);
            }
        }

        if (hitAnyEnemy && frostPulseVfx != null)
        {
            frostPulseVfx.SendMessage("Play", SendMessageOptions.DontRequireReceiver);
        }
    }

    private void OnDrawGizmosSelected()
    {
        float r = tower != null ? tower.EffectiveRange : 9f;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
