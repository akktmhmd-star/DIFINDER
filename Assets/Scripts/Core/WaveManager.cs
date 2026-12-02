using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public struct WaveGroup
    {
        public GameObject enemyPrefab;
        public int count;
        public float spawnInterval;
    }

    [System.Serializable]
    public struct WaveData
    {
        public string waveName;
        public WaveGroup[] groups;
    }

    [SerializeField] private Transform[] waypoints;
    [SerializeField] private WaveData[] waves;

    private readonly List<EnemyHealth> activeEnemies = new List<EnemyHealth>();
    private Coroutine waveRoutine;

    public int CurrentWave { get; private set; }
    public int TotalWaves => waves != null ? waves.Length : 0;
    public bool IsWaveActive { get; private set; }

    public void StartNextWave()
    {
        if (IsWaveActive || CurrentWave >= TotalWaves) return;
        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsGameWon)) return;

        waveRoutine = StartCoroutine(RunWave(waves[CurrentWave]));
        CurrentWave++;
    }

    private IEnumerator RunWave(WaveData wave)
    {
        IsWaveActive = true;

        if (wave.groups != null)
        {
            for (int g = 0; g < wave.groups.Length; g++)
            {
                WaveGroup group = wave.groups[g];
                if (group.enemyPrefab == null || group.count <= 0) continue;

                for (int i = 0; i < group.count; i++)
                {
                    SpawnEnemy(group.enemyPrefab);
                    float wait = Mathf.Max(0.05f, group.spawnInterval);
                    yield return new WaitForSeconds(wait);
                }
            }
        }

        while (activeEnemies.Count > 0)
        {
            activeEnemies.RemoveAll(e => e == null || !e.gameObject.activeInHierarchy);
            yield return null;
        }

        IsWaveActive = false;

        if (CurrentWave >= TotalWaves && GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            GameManager.Instance.TriggerVictory();
        }
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Vector3 spawnPos = (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
            ? waypoints[0].position
            : transform.position;

        GameObject obj = ObjectPool.Instance != null
            ? ObjectPool.Instance.Spawn(prefab, spawnPos, Quaternion.identity)
            : Instantiate(prefab, spawnPos, Quaternion.identity);

        if (obj == null) return;

        EnemyMovement movement = obj.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.SetWaypoints(waypoints);
        }

        EnemyHealth enemyHealth = obj.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyRemoved -= HandleEnemyRemoved;
            enemyHealth.OnEnemyRemoved += HandleEnemyRemoved;
            if (!activeEnemies.Contains(enemyHealth))
            {
                activeEnemies.Add(enemyHealth);
            }
        }
    }

    private void HandleEnemyRemoved(EnemyHealth enemy)
    {
        if (enemy != null)
        {
            enemy.OnEnemyRemoved -= HandleEnemyRemoved;
        }
        activeEnemies.Remove(enemy);
    }
}
