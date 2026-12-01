using System.Collections;
using UnityEngine;

public class SniperHero : HeroController
{
    [Header("Skill 1: Headshot")]
    public int headshotBaseDamage = 360;
    public float headshotSearchRadius = 35f;
    public GameObject headshotEffectPrefab;

    [Header("Skill 2: Piercing Shot")]
    public int piercingBaseDamage = 240;
    public float piercingRange = 30f;
    public float lineHitWidth = 1.6f;
    public GameObject piercingEffectPrefab;

    [Header("Skill 3: Critical Damage Buff")]
    public float critBuffDuration = 6f;
    public float critDamageMultiplier = 2.2f;
    public float critShotInterval = 0.75f;
    public int critShotBaseDamage = 190;
    public GameObject critEffectPrefab;

    private bool isCritBuffActive;

    protected override void Awake()
    {
        base.Awake();
        heroName = "Sniper";
    }

    protected override bool ExecuteSkill1(Vector3 worldPoint)
    {
        EnemyHealth target = FindBestTargetNearPoint(worldPoint, headshotSearchRadius);
        if (target == null) return false;

        Vector3 aimPos = target.transform.position + Vector3.up * 1.1f;
        SpawnEffect(headshotEffectPrefab, aimPos, 10);

        float critBonus = isCritBuffActive ? critDamageMultiplier : 1f;
        int finalDamage = Mathf.RoundToInt(headshotBaseDamage * HeroPowerMultiplier * critBonus);
        target.TakeDamage(finalDamage);
        return true;
    }

    protected override bool ExecuteSkill2(Vector3 worldPoint)
    {
        Vector3 flatTarget = new Vector3(worldPoint.x, transform.position.y, worldPoint.z);
        Vector3 direction = flatTarget - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.forward;
        }
        else
        {
            direction.Normalize();
            transform.rotation = Quaternion.LookRotation(direction);
        }

        float critBonus = isCritBuffActive ? critDamageMultiplier : 1f;
        int lineDamage = Mathf.RoundToInt(piercingBaseDamage * HeroPowerMultiplier * critBonus);

        Collider[] hits = Physics.OverlapSphere(transform.position + direction * (piercingRange * 0.5f), piercingRange * 0.5f);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;

            float forwardProj = Vector3.Dot(toEnemy, direction);
            if (forwardProj < 0f || forwardProj > piercingRange) continue;

            Vector3 closestOnLine = transform.position + direction * forwardProj;
            float perpDist = Vector3.Distance(new Vector3(enemy.transform.position.x, transform.position.y, enemy.transform.position.z), closestOnLine);

            if (perpDist <= lineHitWidth)
            {
                SpawnEffect(piercingEffectPrefab, enemy.transform.position + Vector3.up * 0.8f, 15);
                enemy.TakeDamage(lineDamage);
            }
        }

        return true;
    }

    protected override bool ExecuteSkill3(Vector3 worldPoint)
    {
        StartCoroutine(CriticalDamageRoutine());
        return true;
    }

    private IEnumerator CriticalDamageRoutine()
    {
        isCritBuffActive = true;
        float elapsed = 0f;

        while (elapsed < critBuffDuration)
        {
            EnemyHealth target = FindStrongestEnemyInRange(transform.position, piercingRange);
            if (target != null && !target.IsDead)
            {
                int dmg = Mathf.RoundToInt(critShotBaseDamage * critDamageMultiplier * HeroPowerMultiplier);
                SpawnEffect(critEffectPrefab, target.transform.position + Vector3.up * 0.9f, 15);
                target.TakeDamage(dmg);
            }

            elapsed += critShotInterval;
            yield return new WaitForSeconds(critShotInterval);
        }

        isCritBuffActive = false;
    }

    private EnemyHealth FindBestTargetNearPoint(Vector3 point, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(point, radius);
        EnemyHealth best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            float d = Vector3.Distance(point, enemy.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = enemy;
            }
        }

        return best;
    }

    private EnemyHealth FindStrongestEnemyInRange(Vector3 origin, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(origin, radius);
        EnemyHealth strongest = null;
        int highestHp = -1;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hit = hits[i];
            if (hit == null || !hit.CompareTag("Enemy")) continue;

            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.IsDead || !enemy.gameObject.activeInHierarchy) continue;

            if (enemy.CurrentHealth > highestHp)
            {
                highestHp = enemy.CurrentHealth;
                strongest = enemy;
            }
        }

        return strongest;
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
