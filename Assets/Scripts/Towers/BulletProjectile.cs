using UnityEngine;

public class BulletProjectile : MonoBehaviour, IPoolable
{
    [Header("Projectile Settings")]
    public float defaultSpeed = 28f;
    public float hitRadius = 0.35f;
    public float maxLifetime = 3f;

    [Header("Optional Hit VFX")]
    public GameObject hitEffectPrefab;

    private EnemyHealth targetEnemy;
    private Vector3 lastTargetPosition;
    private int damageAmount;
    private float moveSpeed;
    private float lifeTimer;
    private bool hasTarget;

    public void OnSpawned()
    {
        targetEnemy = null;
        lastTargetPosition = Vector3.zero;
        damageAmount = 0;
        moveSpeed = defaultSpeed;
        lifeTimer = 0f;
        hasTarget = false;
    }

    public void OnDespawned()
    {
        targetEnemy = null;
        hasTarget = false;
        lifeTimer = 0f;
    }

    public void Initialize(EnemyHealth target, int damage, float speed)
    {
        targetEnemy = target;
        damageAmount = Mathf.Max(1, damage);
        moveSpeed = speed > 0f ? speed : defaultSpeed;
        lifeTimer = 0f;
        hasTarget = true;

        if (targetEnemy != null)
        {
            lastTargetPosition = GetAimPoint(targetEnemy);
        }
    }

    private void Update()
    {
        if (!hasTarget)
        {
            DespawnSelf();
            return;
        }

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= maxLifetime)
        {
            DespawnSelf();
            return;
        }

        if (targetEnemy != null && !targetEnemy.IsDead && targetEnemy.gameObject.activeInHierarchy)
        {
            lastTargetPosition = GetAimPoint(targetEnemy);
        }

        Vector3 toPoint = lastTargetPosition - transform.position;
        float step = moveSpeed * Time.deltaTime;

        if (toPoint.magnitude <= step || toPoint.magnitude <= hitRadius)
        {
            Impact();
            return;
        }

        Vector3 direction = toPoint.normalized;
        transform.position += direction * step;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Impact()
    {
        if (targetEnemy != null && !targetEnemy.IsDead && targetEnemy.gameObject.activeInHierarchy)
        {
            float dist = Vector3.Distance(transform.position, GetAimPoint(targetEnemy));
            if (dist <= hitRadius + 0.6f)
            {
                targetEnemy.TakeDamage(damageAmount);
            }
        }

        if (hitEffectPrefab != null)
        {
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.Spawn(hitEffectPrefab, transform.position, Quaternion.identity, warmupCount: 15);
            }
            else
            {
                GameObject vfx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(vfx, 1.5f);
            }
        }

        DespawnSelf();
    }

    private Vector3 GetAimPoint(EnemyHealth enemy)
    {
        return enemy.transform.position + Vector3.up * 0.7f;
    }

    private void DespawnSelf()
    {
        hasTarget = false;

        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
