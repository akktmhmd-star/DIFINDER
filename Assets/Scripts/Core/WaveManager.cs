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
        [Min(0.1f)] public float healthMultiplier;
        [Min(0.1f)] public float speedMultiplier;
        [Min(0.1f)] public float baseDamageMultiplier;
        [Min(0f)] public float rewardMultiplier;
        public string tacticalRole;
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
        BuildMissionWaveSet();
        OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);
        if (startFirstWaveAutomatically)
            StartNextWave();
    }

    public void BeginMission()
    {
        if (waveRoutine != null)
            StopCoroutine(waveRoutine);
        waveRoutine = null;
        IsWaveActive = false;

        List<EnemyHealth> previousEnemies = new List<EnemyHealth>(activeEnemies);
        activeEnemies.Clear();
        for (int i = 0; i < previousEnemies.Count; i++)
        {
            EnemyHealth enemy = previousEnemies[i];
            if (enemy == null) continue;
            enemy.OnEnemyDied -= HandleEnemyDied;
            if (ObjectPool.Instance != null)
                ObjectPool.Instance.Despawn(enemy.gameObject);
            else
                Destroy(enemy.gameObject);
        }

        CurrentWave = 0;
        BuildMissionWaveSet();
        OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);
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


    private void BuildMissionWaveSet()
    {
        int mission = LevelManager.Instance != null ? Mathf.Clamp(LevelManager.Instance.currentLevelIndex, 1, 18) : 1;
        GameObject baseEnemy = null;
        if (waves != null && waves.Count > 0 && waves[0] != null && waves[0].groups != null && waves[0].groups.Count > 0)
            baseEnemy = waves[0].groups[0].enemyPrefab;
        if (baseEnemy == null)
        {
            Debug.LogError("Campaign waves were not configured: the base enemy prefab is missing.", this);
            return;
        }

        // Each campaign chapter has five authored tactical waves. Roles are expressed
        // through distinct combat stat profiles until dedicated enemy prefabs are bound.
        string[][] roles =
        {
            new[] { "Scout", "Raider", "Bulwark", "Saboteur", "Siege Brute" },
            new[] { "Tracker", "Pursuer", "Raider", "Flanker", "Tracker Alpha" },
            new[] { "Raider", "Pump Saboteur", "Bulwark", "Dune Rig", "Dune-Rig Raider" },
            new[] { "Dune Scout", "Flanker", "Sand Bulwark", "Saboteur", "Convoy Breaker" },
            new[] { "Scavenger", "Raider", "Reservoir Guard", "Siege", "Reservoir Mauler" },
            new[] { "Cinder Scout", "Workshop Raider", "Fuel Saboteur", "Bulwark", "Cinder Engine" },
            new[] { "Frost Scout", "Warden", "Flanker", "Siege", "Frost Warden" },
            new[] { "Whiteout Stalker", "Snow Raider", "Avalanche Guard", "Flanker", "Whiteout Stalker" },
            new[] { "Signal Mimic", "Oath Guard", "Saboteur", "Heavy Guard", "Oathbreaker" },
            new[] { "Canyon Scout", "Convoy Raider", "Flanker", "Route Saboteur", "Canyon Hunter" },
            new[] { "Choir Wisp", "Archive Raider", "Bulwark", "Resonance Thief", "Choir Breaker" },
            new[] { "Disruptor", "Choir Wisp", "Flanker", "Signal Leech", "Resonance Warden" },
            new[] { "Vault Scout", "Sentinel", "Archive Guard", "Saboteur", "Vault Sentinel" },
            new[] { "Rift Stalker", "Riftling", "Bulwark", "Rift Warden", "Rift Titan" },
            new[] { "Echo Scout", "False Marshal", "Signal Mimic", "Crown Guard", "Echo Marshal" },
            new[] { "Capital Raider", "Crown Guard", "Siege", "Evacuation Hunter", "Crown Vanguard" },
            new[] { "Crown Guard", "Siege", "Saboteur", "Hollow Elite", "The Hollow Crown" },
            new[] { "First Echo", "Network Wraith", "Crown Remnant", "Core Breaker", "The First Signal" }
        };
        int[] counts = { 5 + mission, 7 + mission, 8 + mission, 10 + mission, 1 };
        float[] health = { 0.8f, 1f, 1.25f, 1.5f, 3.5f };
        float[] speed = { 1.15f, 1f, 0.82f, 1.1f, 0.72f };
        float[] damage = { 0.8f, 1f, 1.25f, 1.5f, 3f };
        float[] reward = { 0.8f, 1f, 1.25f, 1.5f, 5f };
        waves = new List<WaveData>();
        for (int i = 0; i < 5; i++)
        {
            float chapterScale = 1f + ((mission - 1) * 0.075f);
            WaveData data = new WaveData { waveTitle = "Chapter " + mission + " / " + roles[mission - 1][i] };
            data.groups.Add(new WaveGroup
            {
                enemyPrefab = baseEnemy,
                count = i == 4 ? 1 : counts[i],
                spawnInterval = i == 4 ? 0.05f : Mathf.Max(0.45f, 1.15f - (mission * 0.08f)),
                delayBeforeGroup = i == 4 ? 1.5f : (i == 0 ? 0f : 0.6f),
                healthMultiplier = health[i] * chapterScale,
                speedMultiplier = speed[i],
                baseDamageMultiplier = damage[i] * chapterScale,
                rewardMultiplier = reward[i],
                tacticalRole = roles[mission - 1][i]
            });
            waves.Add(data);
        }
        CurrentWave = 0;
        Debug.Log("DIFINDER campaign configured: mission " + mission + ", five tactical waves.", this);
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
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);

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
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);
            yield return null;
        }

        IsWaveActive = false;
        waveRoutine = null;

        // A failed or empty wave must remain retryable; it must never award a false victory.
        if (spawnFailed || spawnedCount == 0 || IsTerminalState())
            yield break;

        CurrentWave++;
        OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);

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

        WaveGroup activeGroup = waves[CurrentWave].groups.Find(g => g.enemyPrefab == prefab);
        health.ApplyCombatProfile(activeGroup.healthMultiplier, activeGroup.baseDamageMultiplier, activeGroup.rewardMultiplier);
        movement.ApplySpeedMultiplier(activeGroup.speedMultiplier);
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
        CampaignDirector.Instance?.ReportWaveProgress(CurrentWave, TotalWaves, activeEnemies.Count);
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
