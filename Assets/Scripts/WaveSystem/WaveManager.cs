using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Route & Spawn")]
    public Transform spawnPoint;
    public Transform[] routeWaypoints;

    [Header("Waves")]
    public List<EnemyWave> waves = new List<EnemyWave>();

    public event Action<int, int, bool> OnWaveStateChanged;

    private int currentWaveIndex = 0;
    private int activeEnemiesCount = 0;
    private bool spawning = false;

    public int CurrentWaveNumber => Mathf.Min(currentWaveIndex, waves.Count);
    public int TotalWaves => waves.Count;
    public bool IsSpawning => spawning;
    public int ActiveEnemiesCount => activeEnemiesCount;

    private void Start()
    {
        OnWaveStateChanged?.Invoke(0, waves.Count, false);
    }

    public void StartNextWave()
    {
        if (spawning) return;
        if (currentWaveIndex >= waves.Count) return;
        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory)) return;

        StartCoroutine(SpawnWaveRoutine(waves[currentWaveIndex]));
    }

    private IEnumerator SpawnWaveRoutine(EnemyWave wave)
    {
        spawning = true;
        currentWaveIndex++;
        OnWaveStateChanged?.Invoke(currentWaveIndex, waves.Count, spawning);

        float interval = wave.spawnRate > 0f ? 1f / wave.spawnRate : 0.25f;

        for (int i = 0; i < wave.enemyCount; i++)
        {
            if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory))
            {
                spawning = false;
                OnWaveStateChanged?.Invoke(currentWaveIndex, waves.Count, spawning);
                yield break;
            }

            SpawnSingleEnemy(wave.enemyPrefab);
            yield return new WaitForSeconds(interval);
        }

        spawning = false;
        OnWaveStateChanged?.Invoke(currentWaveIndex, waves.Count, spawning);

        // عند إنهاء آخر موجة، ننتظر هزيمة جميع الأعداء المتبقين لإعلان الفوز
        if (currentWaveIndex >= waves.Count)
        {
            while (activeEnemiesCount > 0)
            {
                yield return null;
            }

            if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
            {
                GameManager.Instance.TriggerVictory();
            }
        }
    }

    private void SpawnSingleEnemy(GameObject prefab)
    {
        if (prefab == null || spawnPoint == null) return;

        GameObject enemyObj = ObjectPool.Instance != null
            ? ObjectPool.Instance.Spawn(prefab, spawnPoint.position, Quaternion.identity)
            : Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        if (enemyObj == null) return;

        activeEnemiesCount++;

        EnemyHealth health = enemyObj.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.ResetHealth();
            health.OnEnemyDied -= HandleEnemyDied;
            health.OnEnemyDied += HandleEnemyDied;
        }

        EnemyMovement movement = enemyObj.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.SetWaypoints(routeWaypoints);
        }
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        if (enemy != null)
        {
            enemy.OnEnemyDied -= HandleEnemyDied;
        }

        activeEnemiesCount = Mathf.Max(0, activeEnemiesCount - 1);
    }
}
