using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyMovement : MonoBehaviour, IPoolable
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float waypointReachThreshold = 0.15f;
    public float rotationSpeed = 10f;

    private Transform[] waypoints;
    private int currentWaypointIndex = 0;

    private float slowTimer = 0f;
    private float currentSlowFactor = 0f;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    public void OnSpawned()
    {
        currentWaypointIndex = 0;
        slowTimer = 0f;
        currentSlowFactor = 0f;
    }

    public void OnDespawned()
    {
        slowTimer = 0f;
        currentSlowFactor = 0f;
    }

    public void SetWaypoints(Transform[] routeWaypoints)
    {
        waypoints = routeWaypoints;
        currentWaypointIndex = 0;
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        float clampedSlow = Mathf.Clamp(slowPercent, 0f, 0.85f);
        if (clampedSlow >= currentSlowFactor || slowTimer <= 0f)
        {
            currentSlowFactor = clampedSlow;
        }
        slowTimer = Mathf.Max(slowTimer, duration);
    }

    public float GetProgressScore()
    {
        if (waypoints == null || waypoints.Length == 0)
            return 0f;

        if (currentWaypointIndex >= waypoints.Length)
            return waypoints.Length * 1000f;

        Transform target = waypoints[currentWaypointIndex];
        float distToTarget = target != null ? Vector3.Distance(transform.position, target.position) : 0f;
        return (currentWaypointIndex * 1000f) - distToTarget;
    }

    private void Update()
    {
        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        if (waypoints == null || waypoints.Length == 0)
            return;

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                slowTimer = 0f;
                currentSlowFactor = 0f;
            }
        }

        if (currentWaypointIndex >= waypoints.Length)
        {
            ReachBase();
            return;
        }

        Transform target = waypoints[currentWaypointIndex];
        if (target == null)
        {
            currentWaypointIndex++;
            return;
        }

        float effectiveSpeed = moveSpeed * (1f - currentSlowFactor);
        Vector3 toTarget = target.position - transform.position;
        float distanceThisFrame = effectiveSpeed * Time.deltaTime;

        if (toTarget.magnitude <= waypointReachThreshold || toTarget.magnitude <= distanceThisFrame)
        {
            transform.position = target.position;
            currentWaypointIndex++;
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * distanceThisFrame;

        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
        if (flatDir.sqrMagnitude > 0.0001f)
        {
            Quaternion lookRot = Quaternion.LookRotation(flatDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void ReachBase()
    {
        int dmg = enemyHealth != null ? enemyHealth.baseDamageOnReach : 1;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.DamageBase(dmg);
        }

        if (enemyHealth != null)
        {
            enemyHealth.Die(grantGold: false);
        }
        else if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
