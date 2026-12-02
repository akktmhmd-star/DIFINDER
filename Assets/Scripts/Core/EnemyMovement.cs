using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private int fortressDamage = 15;
    [SerializeField] private float waypointReachThreshold = 0.25f;

    private Transform[] waypoints;
    private int waypointIndex;
    private EnemyHealth health;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        waypointIndex = 0;
    }

    public void SetWaypoints(Transform[] pathWaypoints)
    {
        waypoints = pathWaypoints;
        waypointIndex = 0;
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
        }
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        if (waypointIndex >= waypoints.Length)
        {
            if (health != null) health.ReachFortress(fortressDamage);
            else gameObject.SetActive(false);
            return;
        }

        Transform target = waypoints[waypointIndex];
        if (target == null)
        {
            waypointIndex++;
            return;
        }

        float slowMult = health != null ? health.CurrentSlowMultiplier : 1f;
        Vector3 direction = target.position - transform.position;
        float distance = direction.magnitude;

        if (distance <= waypointReachThreshold)
        {
            waypointIndex++;
            return;
        }

        Vector3 step = direction.normalized * (moveSpeed * slowMult * Time.deltaTime);
        if (step.magnitude >= distance)
        {
            transform.position = target.position;
            waypointIndex++;
        }
        else
        {
            transform.position += step;
            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion lookRot = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 12f * Time.deltaTime);
            }
        }
    }
}
