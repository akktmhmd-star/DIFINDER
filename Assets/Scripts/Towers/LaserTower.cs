using UnityEngine;

[RequireComponent(typeof(Tower))]
public class LaserTower : MonoBehaviour
{
    [Header("Laser Settings")]
    public LineRenderer laserLine;
    public Transform turretPivot;
    public Transform firePoint;
    public float rotationSpeed = 12f;
    public float damageTickInterval = 0.25f;

    [Header("Optional Impact VFX")]
    public GameObject hitSparkPrefab;
    public float sparkCooldown = 0.12f;

    private Tower tower;
    private EnemyHealth currentTarget;
    private float tickTimer;
    private float sparkTimer;

    private void Awake()
    {
        tower = GetComponent<Tower>();

        if (laserLine != null)
        {
            laserLine.positionCount = 2;
            laserLine.enabled = false;
        }
    }

    private void OnEnable()
    {
        currentTarget = null;
        tickTimer = 0f;
        sparkTimer = 0f;
        if (laserLine != null)
        {
            laserLine.enabled = false;
        }
    }

    private void OnDisable()
    {
        if (laserLine != null)
        {
            laserLine.enabled = false;
        }
    }

    private void Update()
    {
        if (tower == null) return;

        currentTarget = FindTargetInRange();

        if (currentTarget == null || currentTarget.IsDead || !currentTarget.gameObject.activeInHierarchy)
        {
            currentTarget = null;
            tickTimer = 0f;
            if (laserLine != null)
            {
                laserLine.enabled = false;
            }
            return;
        }

        Vector3 aimPoint = currentTarget.transform.position + Vector3.up * 0.7f;
        RotateTowardsTarget(aimPoint);

        Vector3 startPos = firePoint != null
            ? firePoint.position
            : (turretPivot != null ? turretPivot.position + Vector3.up * 0.5f : transform.position + Vector3.up * 1.2f);

        if (laserLine != null)
        {
            laserLine.enabled = true;
            laserLine.SetPosition(0, startPos);
            laserLine.SetPosition(1, aimPoint);
        }

        tickTimer += Time.deltaTime;
        sparkTimer += Time.deltaTime;

        if (tickTimer >= damageTickInterval)
        {
            float ticksPerSecond = 1f / Mathf.Max(0.05f, damageTickInterval);
            float scaledDamagePerTick = (tower.EffectiveDamage * tower.EffectiveFireRate) / ticksPerSecond;
            int finalTickDamage = Mathf.Max(1, Mathf.RoundToInt(scaledDamagePerTick));

            currentTarget.TakeDamage(finalTickDamage);
            tickTimer = 0f;
        }

        if (hitSparkPrefab != null && sparkTimer >= sparkCooldown)
        {
            sparkTimer = 0f;
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.Spawn(hitSparkPrefab, aimPoint, Quaternion.identity, warmupCount: 10);
            }
            else
            {
                GameObject vfx = Instantiate(hitSparkPrefab, aimPoint, Quaternion.identity);
                Destroy(vfx, 1f);
            }
        }
    }

    private void RotateTowardsTarget(Vector3 targetPosition)
    {
        Transform pivot = turretPivot != null ? turretPivot : transform;
        Vector3 dir = targetPosition - pivot.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion lookRot = Quaternion.LookRotation(dir);
        pivot.rotation = Quaternion.Slerp(pivot.rotation, lookRot, rotationSpeed * Time.deltaTime);
    }

    private EnemyHealth FindTargetInRange()
    {
        float effectiveRange = tower.EffectiveRange;
        Collider[] hits = Physics.OverlapSphere(transform.position, effectiveRange);

        EnemyHealth bestEnemy = null;
        float bestProgress = float.NegativeInfinity;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
            float score = movement != null
                ? movement.GetProgressScore()
                : -Vector3.Distance(transform.position, enemy.transform.position);

            if (score > bestProgress)
            {
                bestProgress = score;
                bestEnemy = enemy;
            }
        }

        return bestEnemy;
    }

    private void OnDrawGizmosSelected()
    {
        float r = tower != null ? tower.EffectiveRange : 11f;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
