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
        if (IsWaveActive || CurrentWave >= TotalWaves || IsTerminalState())
            return;

        if (waveRoutine != null)
            StopCoroutine(waveRoutine);

        waveRoutine = StartCoroutine(RunWave(waves[CurrentWave]));
    }

    private IEnumerator RunWave(WaveData wave)
    {
        IsWaveActive = true;
        yield return new WaitForSeconds(timeBetweenWaves);

        if (wave != null && wave.groups != null)
        {
            foreach (WaveGroup group in wave.groups)
            {
                if (IsTerminalState()) break;
                if (group.delayBeforeGroup > 0f)
                    yield return new WaitForSeconds(group.delayBeforeGroup);

                if (group.enemyPrefab == null || group.count <= 0)
                    continue;

                for (int i = 0; i < group.count; i++)
                {
                    if (IsTerminalState()) break;
                    SpawnEnemy(group.enemyPrefab);
                    OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);
                    if (i < group.count - 1)
                        yield return new WaitForSeconds(Mathf.Max(0.05f, group.spawnInterval));
                }
            }
        }

        while (activeEnemies.Count > 0 && !IsTerminalState())
        {
            activeEnemies.RemoveWhere(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
            OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);
            yield return null;
        }

        IsWaveActive = false;
        if (!IsTerminalState())
        {
            CurrentWave++;
            OnWaveProgressChanged?.Invoke(CurrentWave, TotalWaves, activeEnemies.Count);

            if (CurrentWave >= TotalWaves)
                GameManager.Instance?.TriggerVictory();
        }

        waveRoutine = null;
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Vector3 spawnPosition = routeWaypoints != null && routeWaypoints.Length > 0 && routeWaypoints[0] != null
            ? routeWaypoints[0].position
            : transform.position;

        GameObject enemyObject = ObjectPool.Instance != null
            ? ObjectPool.Instance.Spawn(prefab, spawnPosition, Quaternion.identity)
            : Instantiate(prefab, spawnPosition, Quaternion.identity);

        if (enemyObject == null) return;

        EnemyHealth health = enemyObject.GetComponent<EnemyHealth>();
        EnemyMovement movement = enemyObject.GetComponent<EnemyMovement>();
        if (health == null || movement == null)
        {
            Debug.LogError($"Enemy prefab '{prefab.name}' must include both EnemyHealth and EnemyMovement. The invalid instance was removed.");
            if (ObjectPool.Instance != null)
                ObjectPool.Instance.Despawn(enemyObject);
            else
                Destroy(enemyObject);
            return;
        }

        health.OnEnemyDied -= HandleEnemyDied;
        health.OnEnemyDied += HandleEnemyDied;
        activeEnemies.Add(health);
        movement.SetWaypoints(routeWaypoints);
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        if (enemy != null)
            enemy.OnEnemyDied -= HandleEnemyDied;

        activeEnemies.Remove(enemy);
        OnWaveProgressChanged?.Invoke(CurrentWave + 1, TotalWaves, activeEnemies.Count);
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

        IsWaveActive = false;
    }
}
