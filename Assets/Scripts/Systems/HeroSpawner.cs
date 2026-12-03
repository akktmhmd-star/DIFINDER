using UnityEngine;

public class HeroSpawner : MonoBehaviour
{
    public static HeroSpawner Instance { get; private set; }

    [SerializeField] private GameObject commandoPrefab;
    [SerializeField] private GameObject sniperPrefab;
    [SerializeField] private Transform spawnPoint;

    private GameObject activeHero;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        SpawnSelectedHero();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool SpawnSelectedHero()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("Hero cannot be spawned because SaveSystem is missing.", this);
            return false;
        }

        string heroId = SaveSystem.Instance.CurrentData != null
            ? SaveSystem.Instance.CurrentData.selectedHeroId
            : "Commando";
        GameObject prefab = heroId == "Sniper" ? sniperPrefab : commandoPrefab;

        if (prefab == null)
        {
            Debug.LogError($"The selected hero prefab '{heroId}' is not assigned.", this);
            return false;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : transform.rotation;
        GameObject replacement = Instantiate(prefab, position, rotation);
        if (replacement == null)
            return false;

        if (activeHero != null)
            Destroy(activeHero);

        activeHero = replacement;
        return true;
    }
}
