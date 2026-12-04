using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyMovement : MonoBehaviour, IPoolable
{
    [Header("Movement")]
    [Min(0f)] public float moveSpeed = 3f;
    [Min(0f)] public float waypointReachThreshold = 0.15f;
    [Min(0f)] public float rotationSpeed = 10f;

    private Transform[] waypoints;
    private int currentWaypointIndex;
    private float slowTimer;
    private float currentSlowFactor;
    private EnemyHealth enemyHealth;
    private float authoredMoveSpeed;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        authoredMoveSpeed = Mathf.Max(0f, moveSpeed);
    }

    public void OnSpawned()
    {
        currentWaypointIndex = 0;
        slowTimer = 0f;
        currentSlowFactor = 0f;
        moveSpeed = authoredMoveSpeed;
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();
    }

    public void OnDespawned()
    {
        slowTimer = 0f;
        currentSlowFactor = 0f;
    }

    public void ApplySpeedMultiplier(float multiplier)
    {
        moveSpeed = authoredMoveSpeed * Mathf.Max(0.1f, multiplier);
    }

    public void SetWaypoints(Transform[] routeWaypoints)
    {
        waypoints = routeWaypoints;
        currentWaypointIndex = 0;
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        if (duration <= 0f)
            return;

        float clampedSlow = Mathf.Clamp(slowPercent, 0f, 0.85f);
        if (clampedSlow >= currentSlowFactor || slowTimer <= 0f)
            currentSlowFactor = clampedSlow;

        slowTimer = Mathf.Max(slowTimer, duration);
    }

    public float GetProgressScore()
    {
        if (waypoints == null || waypoints.Length == 0)
            return 0f;

        if (currentWaypointIndex >= waypoints.Length)
            return waypoints.Length * 1000f;

        Transform target = waypoints[currentWaypointIndex];
        if (target == null)
            return currentWaypointIndex * 1000f;

        float distance = Vector3.Distance(transform.position, target.position);
        return (currentWaypointIndex * 1000f) - distance;
    }

    private void Update()
    {
        if ((enemyHealth != null && enemyHealth.IsDead) ||
            waypoints == null || waypoints.Length == 0)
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

        float effectiveSpeed = Mathf.Max(0f, moveSpeed) * (1f - currentSlowFactor);
        float distanceThisFrame = effectiveSpeed * Time.deltaTime;
        Vector3 toTarget = target.position - transform.position;
        float distanceSquared = toTarget.sqrMagnitude;
        float reachDistance = Mathf.Max(0f, waypointReachThreshold);
        float reachDistanceSquared = reachDistance * reachDistance;

        if (distanceSquared <= reachDistanceSquared ||
            distanceSquared <= distanceThisFrame * distanceThisFrame)
        {
            transform.position = target.position;
            currentWaypointIndex++;
            return;
        }

        Vector3 direction = toTarget / Mathf.Sqrt(distanceSquared);
        transform.position += direction * distanceThisFrame;

        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
        if (flatDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Mathf.Max(0f, rotationSpeed) * Time.deltaTime);
        }
    }

    private void ReachBase()
    {
        int damage = enemyHealth != null ? enemyHealth.baseDamageOnReach : 1;

        if (GameManager.Instance != null)
            GameManager.Instance.DamageBase(damage);

        if (enemyHealth != null)
            enemyHealth.Die(grantGold: false);
        else if (ObjectPool.Instance != null)
            ObjectPool.Instance.Despawn(gameObject);
        else
            Destroy(gameObject);
    }
}
