using UnityEngine;

public class RocketProjectile : MonoBehaviour, IPoolable
{
    [Header("Rocket Movement")]
    public float defaultSpeed = 16f;
    public float maxLifetime = 5f;

    [Header("AoE Explosion")]
    public float explosionRadius = 4f;
    [Range(0.1f, 0.9f)]
    public float minEdgeDamageRatio = 0.35f;

    [Header("Effects")]
    public GameObject explosionEffectPrefab;

    private EnemyHealth targetEnemy;
    private Vector3 lastTargetPosition;
    private int rocketDamage;
    private float moveSpeed;
    private float radius;
    private float lifeTimer;
    private bool isActiveRocket;

    public void OnSpawned()
    {
        targetEnemy = null;
        lastTargetPosition = Vector3.zero;
        rocketDamage = 0;
        moveSpeed = defaultSpeed;
        radius = explosionRadius;
        lifeTimer = 0f;
        isActiveRocket = false;
    }

    public void OnDespawned()
    {
        targetEnemy = null;
        isActiveRocket = false;
        lifeTimer = 0f;
    }

    public void Initialize(EnemyHealth target, int damage, float speed, float aoERadius)
    {
        targetEnemy = target;
        rocketDamage = Mathf.Max(1, damage);
        moveSpeed = speed > 0f ? speed : defaultSpeed;
        radius = aoERadius > 0.1f ? aoERadius : explosionRadius;
        lifeTimer = 0f;
        isActiveRocket = true;

        if (targetEnemy != null)
        {
            lastTargetPosition = GetAimPoint(targetEnemy);
        }
    }

    private void Update()
    {
        if (!isActiveRocket)
        {
            DespawnSelf();
            return;
        }

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= maxLifetime)
        {
            Explode();
            return;
        }

        if (targetEnemy != null && !targetEnemy.IsDead && targetEnemy.gameObject.activeInHierarchy)
        {
            lastTargetPosition = GetAimPoint(targetEnemy);
        }

        Vector3 toTarget = lastTargetPosition - transform.position;
        float step = moveSpeed * Time.deltaTime;

        if (toTarget.magnitude <= step)
        {
            transform.position = lastTargetPosition;
            Explode();
            return;
        }

        Vector3 direction = toTarget.normalized;
        transform.position += direction * step;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.Spawn(explosionEffectPrefab, transform.position, Quaternion.identity, warmupCount: 10);
            }
            else
            {
                GameObject vfx = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
                Destroy(vfx, 3f);
            }
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            float distToCenter = Vector3.Distance(transform.position, enemy.transform.position);
            float normalizedDist = Mathf.Clamp01(distToCenter / Mathf.Max(0.01f, radius));
            float damageMultiplier = Mathf.Lerp(1f, minEdgeDamageRatio, normalizedDist);

            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(rocketDamage * damageMultiplier));
            enemy.TakeDamage(finalDamage);
        }

        DespawnSelf();
    }

    private Vector3 GetAimPoint(EnemyHealth enemy)
    {
        return enemy.transform.position + Vector3.up * 0.7f;
    }

    private void DespawnSelf()
    {
        isActiveRocket = false;

        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
