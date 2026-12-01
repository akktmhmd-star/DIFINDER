using System.Collections;
using UnityEngine;

public class CommandoHero : HeroController
{
    [Header("Skill 1: Grenade (AoE)")]
    public int grenadeBaseDamage = 140;
    public float grenadeRadius = 4.5f;
    public GameObject grenadeExplosionPrefab;

    [Header("Skill 2: Rapid Fire Buff")]
    public float rapidFireDuration = 5f;
    public float rapidFireDamageMultiplier = 1.6f;
    public float rapidFireRadius = 9f;
    public int rapidFireShotDamage = 45;
    public float rapidFireInterval = 0.25f;
    public GameObject rapidShotVfxPrefab;

    [Header("Skill 3: Air Strike")]
    public int airStrikeWaves = 5;
    public float airStrikeRadius = 5f;
    public int airStrikeDamagePerWave = 110;
    public float airStrikeInterval = 0.25f;
    public GameObject airStrikeExplosionPrefab;

    protected override void Awake()
    {
        base.Awake();
        heroName = "Commando";
    }

    protected override bool ExecuteSkill1(Vector3 worldPoint)
    {
        Vector3 impactPos = new Vector3(worldPoint.x, transform.position.y, worldPoint.z);
        SpawnEffect(grenadeExplosionPrefab, impactPos, 15);

        int finalDamage = Mathf.RoundToInt(grenadeBaseDamage * HeroPowerMultiplier);
        DamageEnemiesInRadius(impactPos, grenadeRadius, finalDamage);
        return true;
    }

    protected override bool ExecuteSkill2(Vector3 worldPoint)
    {
        StartCoroutine(RapidFireRoutine());
        return true;
    }

    protected override bool ExecuteSkill3(Vector3 worldPoint)
    {
        Vector3 centerPos = new Vector3(worldPoint.x, transform.position.y, worldPoint.z);
        StartCoroutine(AirStrikeRoutine(centerPos));
        return true;
    }

    private IEnumerator RapidFireRoutine()
    {
        float elapsed = 0f;
        int dmg = Mathf.RoundToInt(rapidFireShotDamage * rapidFireDamageMultiplier * HeroPowerMultiplier);

        while (elapsed < rapidFireDuration)
        {
            EnemyHealth target = FindNearestEnemy(transform.position, rapidFireRadius);
            if (target != null && !target.IsDead)
            {
                Vector3 hitPoint = target.transform.position + Vector3.up * 0.7f;
                SpawnEffect(rapidShotVfxPrefab, hitPoint, 20);
                target.TakeDamage(dmg);
            }

            elapsed += rapidFireInterval;
            yield return new WaitForSeconds(rapidFireInterval);
        }
    }

    private IEnumerator AirStrikeRoutine(Vector3 center)
    {
        int dmg = Mathf.RoundToInt(airStrikeDamagePerWave * HeroPowerMultiplier);

        for (int i = 0; i < airStrikeWaves; i++)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * (airStrikeRadius * 0.65f);
            Vector3 strikePos = center + new Vector3(randomOffset.x, 0f, randomOffset.y);

            SpawnEffect(airStrikeExplosionPrefab, strikePos, 15);
            DamageEnemiesInRadius(strikePos, airStrikeRadius * 0.65f, dmg);

            yield return new WaitForSeconds(airStrikeInterval);
        }
    }

    private void DamageEnemiesInRadius(Vector3 center, float radius, int damage)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            enemy.TakeDamage(damage);
        }
    }

    private EnemyHealth FindNearestEnemy(Vector3 origin, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(origin, radius);
        EnemyHealth nearest = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            float d = Vector3.Distance(origin, enemy.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                nearest = enemy;
            }
        }

        return nearest;
    }

    private void SpawnEffect(GameObject prefab, Vector3 position, int warmup)
    {
        if (prefab == null) return;

        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Spawn(prefab, position, Quaternion.identity, warmup);
        }
        else
        {
            GameObject go = Instantiate(prefab, position, Quaternion.identity);
            Destroy(go, 2.5f);
        }
    }
}
