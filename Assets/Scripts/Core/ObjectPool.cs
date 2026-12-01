using System.Collections.Generic;
using UnityEngine;

public interface IPoolable
{
    void OnSpawned();
    void OnDespawned();
}

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance;

    [Header("Pool Settings")]
    public int defaultWarmupCount = 15;
    public int maxPoolSizePerPrefab = 250;

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
    private readonly Dictionary<GameObject, Transform> prefabContainers = new Dictionary<GameObject, Transform>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, int warmupCount = -1)
    {
        if (prefab == null) return null;

        int initialCount = warmupCount >= 0 ? warmupCount : defaultWarmupCount;

        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
            EnsureContainer(prefab);
            WarmupPool(prefab, queue, initialCount);
        }

        GameObject obj = null;
        while (queue.Count > 0 && obj == null)
        {
            obj = queue.Dequeue();
        }

        if (obj == null)
        {
            obj = CreateInstance(prefab);
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        NotifySpawned(obj);
        return obj;
    }

    public void Despawn(GameObject instance)
    {
        if (instance == null) return;

        NotifyDespawned(instance);
        instance.SetActive(false);

        if (!instanceToPrefab.TryGetValue(instance, out GameObject prefab) || prefab == null)
        {
            Destroy(instance);
            return;
        }

        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
            EnsureContainer(prefab);
        }

        if (queue.Count >= maxPoolSizePerPrefab)
        {
            instanceToPrefab.Remove(instance);
            Destroy(instance);
            return;
        }

        if (prefabContainers.TryGetValue(prefab, out Transform container) && container != null)
        {
            instance.transform.SetParent(container, false);
        }

        queue.Enqueue(instance);
    }

    private GameObject CreateInstance(GameObject prefab)
    {
        EnsureContainer(prefab);
        Transform parent = prefabContainers.TryGetValue(prefab, out Transform c) ? c : transform;
        GameObject obj = Instantiate(prefab, parent);
        instanceToPrefab[obj] = prefab;
        return obj;
    }

    private void EnsureContainer(GameObject prefab)
    {
        if (prefabContainers.ContainsKey(prefab)) return;

        GameObject containerObj = new GameObject($"Pool_{prefab.name}");
        containerObj.transform.SetParent(transform, false);
        prefabContainers[prefab] = containerObj.transform;
    }

    private void WarmupPool(GameObject prefab, Queue<GameObject> queue, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = CreateInstance(prefab);
            obj.SetActive(false);
            queue.Enqueue(obj);
        }
    }

    private void NotifySpawned(GameObject obj)
    {
        IPoolable[] poolables = obj.GetComponents<IPoolable>();
        for (int i = 0; i < poolables.Length; i++)
        {
            poolables[i].OnSpawned();
        }
    }

    private void NotifyDespawned(GameObject obj)
    {
        IPoolable[] poolables = obj.GetComponents<IPoolable>();
        for (int i = 0; i < poolables.Length; i++)
        {
            poolables[i].OnDespawned();
        }
    }
}
