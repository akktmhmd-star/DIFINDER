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
    [Min(0)] public int defaultWarmupCount = 15;
    [Min(1)] public int maxPoolSizePerPrefab = 250;

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
    private readonly Dictionary<GameObject, Transform> prefabContainers = new Dictionary<GameObject, Transform>();
    private readonly Dictionary<GameObject, IPoolable[]> poolableComponents = new Dictionary<GameObject, IPoolable[]>();
    private readonly HashSet<GameObject> pooledInstances = new HashSet<GameObject>();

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
        if (prefab == null)
            return null;

        int initialCount = warmupCount >= 0 ? warmupCount : Mathf.Max(0, defaultWarmupCount);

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
            if (obj != null)
                pooledInstances.Remove(obj);
        }

        if (obj == null)
            obj = CreateInstance(prefab);

        if (obj == null)
            return null;

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        NotifySpawned(obj);
        return obj;
    }

    public void Despawn(GameObject instance)
    {
        if (instance == null || pooledInstances.Contains(instance))
            return;

        NotifyDespawned(instance);
        instance.SetActive(false);

        if (!instanceToPrefab.TryGetValue(instance, out GameObject prefab) || prefab == null ||
            !pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            RemoveInstanceCaches(instance);
            Destroy(instance);
            return;
        }

        if (queue.Count >= Mathf.Max(1, maxPoolSizePerPrefab))
        {
            RemoveInstanceCaches(instance);
            Destroy(instance);
            return;
        }

        if (prefabContainers.TryGetValue(prefab, out Transform container) && container != null)
            instance.transform.SetParent(container, false);

        pooledInstances.Add(instance);
        queue.Enqueue(instance);
    }

    private GameObject CreateInstance(GameObject prefab)
    {
        if (prefab == null)
            return null;

        EnsureContainer(prefab);
        Transform parent = prefabContainers.TryGetValue(prefab, out Transform container) ? container : transform;
        GameObject obj = Instantiate(prefab, parent);
        if (obj == null)
            return null;

        instanceToPrefab[obj] = prefab;
        poolableComponents[obj] = obj.GetComponents<IPoolable>();
        return obj;
    }

    private void EnsureContainer(GameObject prefab)
    {
        if (prefabContainers.ContainsKey(prefab))
            return;

        GameObject containerObj = new GameObject($"Pool_{prefab.name}");
        containerObj.transform.SetParent(transform, false);
        prefabContainers[prefab] = containerObj.transform;
    }

    private void WarmupPool(GameObject prefab, Queue<GameObject> queue, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = CreateInstance(prefab);
            if (obj == null)
                continue;

            obj.SetActive(false);
            pooledInstances.Add(obj);
            queue.Enqueue(obj);
        }
    }

    private void NotifySpawned(GameObject obj)
    {
        if (obj == null || !poolableComponents.TryGetValue(obj, out IPoolable[] components))
            return;

        for (int i = 0; i < components.Length; i++)
        {
            if (components[i] is UnityEngine.Object componentObject && componentObject != null)
                components[i].OnSpawned();
        }
    }

    private void NotifyDespawned(GameObject obj)
    {
        if (obj == null || !poolableComponents.TryGetValue(obj, out IPoolable[] components))
            return;

        for (int i = 0; i < components.Length; i++)
        {
            if (components[i] is UnityEngine.Object componentObject && componentObject != null)
                components[i].OnDespawned();
        }
    }

    private void RemoveInstanceCaches(GameObject instance)
    {
        if (instance == null)
            return;

        instanceToPrefab.Remove(instance);
        poolableComponents.Remove(instance);
        pooledInstances.Remove(instance);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
