using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Serializable]
    public struct WaveGroup
    {
        public GameObject enemyPrefab;
        [Min(0)] public int count;
        [Min(0.05f)] public float spawnInterval;
        [Min(0f)] public float delayBeforeGroup;
    }

    [Serializable]
    public class WaveData
    {
        public string waveTitle;
        public List<WaveGroup> groups = new List<WaveGroup>();
    }

    [Header("Route & Waves")]
    [SerializeField] private Transform[] routeWaypoints;
    [SerializeField] private List<WaveData> waves = new List<WaveData>();
    [SerializeField, Min(0f)] private float timeBetweenWaves = 3f;
    [SerializeField] private bool startFirstWaveAutomatically = false;

    private readonly HashSet<EnemyHealth> activeEnemies = new HashSet<EnemyHealth>();
    private Coroutine waveRoutine;

    public int CurrentWave { get; private set; }
    public int TotalWaves => waves != null ? waves.Count : 0;
    public bool IsWaveActive { get; private set; }
    public int ActiveEnemyCount => activeEnemies.Count;

    public event Action<int, int, int> OnWaveProgressChanged;

    private void Start()
    {
        OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);
        if (startFirstWaveAutomatically)
            StartNextWave();
    }

    public void StartNextWave()
    {
        PruneInactiveEnemies();
        if (IsWaveActive || activeEnemies.Count > 0 || CurrentWave >= TotalWaves || IsTerminalState())
            return;

        if (!ValidateWaveConfiguration(waves[CurrentWave], out string validationError))
        {
            Debug.LogError($"Wave {CurrentWave + 1} cannot start: {validationError}", this);
            return;
        }

        if (waveRoutine != null)
            StopCoroutine(waveRoutine);

        waveRoutine = StartCoroutine(RunWave(waves[CurrentWave]));
    }

    private bool ValidateWaveConfiguration(WaveData wave, out string error)
    {
        if (routeWaypoints == null || routeWaypoints.Length < 2)
        {
            error = "The enemy route must contain at least two waypoints.";
            return false;
        }

        for (int i = 0; i < routeWaypoints.Length; i++)
        {
            if (routeWaypoints[i] == null)
            {
                error = $"Route waypoint {i} is missing.";
                return false;
            }
        }

        if (wave == null || wave.groups == null || wave.groups.Count == 0)
        {
            error = "The wave has no spawn groups.";
            return false;
        }

        bool hasSpawnableGroup = false;
        for (int i = 0; i < wave.groups.Count; i++)
        {
            WaveGroup group = wave.groups[i];
            if (group.count <= 0)
                continue;

            hasSpawnableGroup = true;
            if (group.enemyPrefab == null)
            {
                error = $"Spawn group {i + 1} has a positive count but no enemy prefab.";
                return false;
            }

            if (group.enemyPrefab.GetComponent<EnemyHealth>() == null ||
                group.enemyPrefab.GetComponent<EnemyMovement>() == null)
            {
                error = $"Enemy prefab '{group.enemyPrefab.name}' must have EnemyHealth and EnemyMovement on its root.";
                return false;
            }

            if (float.IsNaN(group.spawnInterval) || float.IsInfinity(group.spawnInterval) ||
                float.IsNaN(group.delayBeforeGroup) || float.IsInfinity(group.delayBeforeGroup))
            {
                error = $"Spawn group {i + 1} contains a non-finite timing value.";
                return false;
            }
        }

        if (!hasSpawnableGroup)
        {
            error = "The wave contains no enemies to spawn.";
            return false;
        }

        error = null;
        return true;
    }

    private IEnumerator RunWave(WaveData wave)
    {
        IsWaveActive = true;
        bool spawnFailed = false;
        int spawnedCount = 0;

        if (timeBetweenWaves > 0f)
            yield return new WaitForSeconds(timeBetweenWaves);

        foreach (WaveGroup group in wave.groups)
        {
            if (IsTerminalState())
                break;

            if (group.delayBeforeGroup > 0f)
                yield return new WaitForSeconds(group.delayBeforeGroup);

            for (int i = 0; i < group.count; i++)
            {
                if (IsTerminalState())
                    break;

                if (!TrySpawnEnemy(group.enemyPrefab))
                {
                    spawnFailed = true;
                    string failedPrefabName = group.enemyPrefab != null ? group.enemyPrefab.name : "<missing prefab>";
                    Debug.LogError($"Wave {CurrentWave + 1} stopped because enemy '{failedPrefabName}' could not be spawned.", this);
                    break;
                }

                spawnedCount++;
                OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);

                if (i < group.count - 1 && group.spawnInterval > 0f)
                    yield return new WaitForSeconds(Mathf.Max(0.05f, group.spawnInterval));
            }

            if (spawnFailed)
                break;
        }

        while (activeEnemies.Count > 0 && !IsTerminalState())
        {
            PruneInactiveEnemies();
            OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);
            yield return null;
        }

        IsWaveActive = false;
        waveRoutine = null;

        // A failed or empty wave must remain retryable; it must never award a false victory.
        if (spawnFailed || spawnedCount == 0 || IsTerminalState())
            yield break;

        CurrentWave++;
        OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);

        if (CurrentWave >= TotalWaves)
            GameManager.Instance?.TriggerVictory();
    }

    private bool TrySpawnEnemy(GameObject prefab)
    {
        if (prefab == null || routeWaypoints == null || routeWaypoints.Length < 2 ||
            routeWaypoints[0] == null || routeWaypoints[1] == null)
            return false;

        Vector3 spawnPosition = routeWaypoints[0].position;
        GameObject enemyObject = ObjectPool.Instance != null
            ? ObjectPool.Instance.Spawn(prefab, spawnPosition, Quaternion.identity)
            : Instantiate(prefab, spawnPosition, Quaternion.identity);

        if (enemyObject == null)
            return false;

        EnemyHealth health = enemyObject.GetComponent<EnemyHealth>();
        EnemyMovement movement = enemyObject.GetComponent<EnemyMovement>();
        if (health == null || movement == null)
        {
            Debug.LogError($"Enemy prefab '{prefab.name}' must include both EnemyHealth and EnemyMovement on its root. The invalid instance was removed.", enemyObject);
            if (ObjectPool.Instance != null)
                ObjectPool.Instance.Despawn(enemyObject);
            else
                Destroy(enemyObject);
            return false;
        }

        health.OnEnemyDied -= HandleEnemyDied;
        health.OnEnemyDied += HandleEnemyDied;
        activeEnemies.Add(health);
        movement.SetWaypoints(routeWaypoints);
        return true;
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        if (enemy != null)
            enemy.OnEnemyDied -= HandleEnemyDied;

        activeEnemies.Remove(enemy);
        OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);
    }

    private void PruneInactiveEnemies()
    {
        activeEnemies.RemoveWhere(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
    }

    private bool IsTerminalState()
    {
        return GameManager.Instance != null &&
               (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory);
    }

    private void OnDisable()
    {
        if (waveRoutine != null)
            StopCoroutine(waveRoutine);

        waveRoutine = null;
        IsWaveActive = false;
    }

    private void OnDestroy()
    {
        foreach (EnemyHealth enemy in activeEnemies)
        {
            if (enemy != null)
                enemy.OnEnemyDied -= HandleEnemyDied;
        }
        activeEnemies.Clear();
    }
}
