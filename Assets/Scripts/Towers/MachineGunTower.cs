using UnityEngine;

public enum MachineGunTargetPriority
{
    First,
    Strongest,
    Closest
}

[RequireComponent(typeof(Tower))]
public class MachineGunTower : MonoBehaviour
{
    [Header("Targeting & Rotation")]
    public MachineGunTargetPriority targetPriority = MachineGunTargetPriority.First;
    public Transform turretPivot;
    public Transform firePoint;
    public float rotationSpeed = 14f;

    [Header("Projectile & VFX (Optional)")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 28f;
    public Component muzzleFlash;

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

        currentTarget = SelectTarget();

        if (currentTarget != null)
        {
            RotateTowardsTarget(currentTarget.transform.position);
        }

        fireTimer += Time.deltaTime;
        float fireInterval = 1f / tower.EffectiveFireRate;

        if (fireTimer >= fireInterval)
        {
            if (currentTarget != null && !currentTarget.IsDead)
            {
                FireAt(currentTarget);
                fireTimer = 0f;
            }
            else
            {
                fireTimer = Mathf.Min(fireTimer, fireInterval);
            }
        }
    }

    private EnemyHealth SelectTarget()
    {
        float effectiveRange = tower.EffectiveRange;
        Collider[] hits = Physics.OverlapSphere(transform.position, effectiveRange);

        EnemyHealth bestTarget = null;
        float bestScore = float.NegativeInfinity;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null) continue;

            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            float distToTower = Vector3.Distance(transform.position, enemy.transform.position);
            float score = 0f;

            switch (targetPriority)
            {
                case MachineGunTargetPriority.Closest:
                    score = -distToTower;
                    break;

                case MachineGunTargetPriority.Strongest:
                    score = enemy.CurrentHealth;
                    break;

                case MachineGunTargetPriority.First:
                    EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
                    score = movement != null ? movement.GetProgressScore() : -distToTower;
                    break;
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    private void RotateTowardsTarget(Vector3 targetPosition)
    {
        Transform pivot = turretPivot != null ? turretPivot : transform;
        Vector3 direction = targetPosition - pivot.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        pivot.rotation = Quaternion.Slerp(pivot.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void FireAt(EnemyHealth target)
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.SendMessage("Play", SendMessageOptions.DontRequireReceiver);
        }

        int dmg = tower.EffectiveDamage;

        if (bulletPrefab != null)
        {
            Vector3 spawnPos = firePoint != null
                ? firePoint.position
                : (turretPivot != null ? turretPivot.position + Vector3.up * 0.5f : transform.position + Vector3.up * 1.2f);

            GameObject bulletObj = ObjectPool.Instance != null
                ? ObjectPool.Instance.Spawn(bulletPrefab, spawnPos, Quaternion.identity, warmupCount: 25)
                : Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

            if (bulletObj != null)
            {
                BulletProjectile bullet = bulletObj.GetComponent<BulletProjectile>();
                if (bullet != null)
                {
                    bullet.Initialize(target, dmg, bulletSpeed);
                    return;
                }
            }
        }

        target.TakeDamage(dmg);
    }

    private void OnDrawGizmosSelected()
    {
        float r = tower != null ? tower.EffectiveRange : 10f;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
