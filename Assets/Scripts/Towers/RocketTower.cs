using UnityEngine;

[RequireComponent(typeof(Tower))]
public class RocketTower : MonoBehaviour
{
    [Header("Rocket & AoE Settings")]
    public GameObject rocketPrefab;
    public float rocketSpeed = 16f;
    public float explosionRadius = 4f;

    [Header("Turret & Muzzle")]
    public Transform turretPivot;
    public Transform launchPoint;
    public float rotationSpeed = 8f;
    public Component launchFlash;

    private Tower tower;
    private float fireTimer;
    private EnemyHealth currentTarget;

    private void Awake()
    {
        tower = GetComponent<Tower>();
    }

    private void OnEnable()
    {
        fireTimer = 0f;
        currentTarget = null;
    }

    private void Update()
    {
        if (tower == null) return;

        currentTarget = FindTargetInRange();

        if (currentTarget != null)
        {
            RotateTurret(currentTarget.transform.position);
        }

        fireTimer += Time.deltaTime;
        float fireInterval = 1f / tower.EffectiveFireRate;

        if (fireTimer >= fireInterval)
        {
            if (currentTarget != null && !currentTarget.IsDead)
            {
                LaunchRocket(currentTarget);
                fireTimer = 0f;
            }
            else
            {
                fireTimer = Mathf.Min(fireTimer, fireInterval);
            }
        }
    }

    private void LaunchRocket(EnemyHealth target)
    {
        if (rocketPrefab == null) return;

        if (launchFlash != null)
        {
            launchFlash.SendMessage("Play", SendMessageOptions.DontRequireReceiver);
        }

        Vector3 spawnPos = launchPoint != null
            ? launchPoint.position
            : (turretPivot != null ? turretPivot.position + Vector3.up * 0.6f : transform.position + Vector3.up * 1.5f);

        GameObject rocketObj = ObjectPool.Instance != null
            ? ObjectPool.Instance.Spawn(rocketPrefab, spawnPos, Quaternion.identity, warmupCount: 12)
            : Instantiate(rocketPrefab, spawnPos, Quaternion.identity);

        if (rocketObj == null) return;

        RocketProjectile projectile = rocketObj.GetComponent<RocketProjectile>();
        if (projectile != null)
        {
            projectile.Initialize(target, tower.EffectiveDamage, rocketSpeed, explosionRadius);
        }
    }

    private void RotateTurret(Vector3 targetPos)
    {
        Transform pivot = turretPivot != null ? turretPivot : transform;
        Vector3 dir = targetPos - pivot.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion lookRot = Quaternion.LookRotation(dir);
        pivot.rotation = Quaternion.Slerp(pivot.rotation, lookRot, rotationSpeed * Time.deltaTime);
    }

    private EnemyHealth FindTargetInRange()
    {
        float effectiveRange = tower.EffectiveRange;
        Collider[] hits = Physics.OverlapSphere(transform.position, effectiveRange);

        EnemyHealth closestEnemy = null;
        float shortestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null) continue;

            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    private void OnDrawGizmosSelected()
    {
        float r = tower != null ? tower.EffectiveRange : 12f;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
