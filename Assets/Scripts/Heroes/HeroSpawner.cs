using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class HeroSpawner : MonoBehaviour
{
    public static HeroSpawner Instance;

    [Header("Hero Prefabs")]
    public GameObject commandoPrefab;
    public GameObject sniperPrefab;

    [Header("Spawn & Ground Raycast")]
    public Transform spawnPoint;
    public LayerMask groundLayerMask = ~0;
    public bool moveOnLeftClickWhenIdle = true;

    public HeroController SpawnedHero { get; private set; }
    public int PendingSkillIndex { get; private set; } = 0;

    public event Action<HeroController> OnHeroSpawned;
    public event Action<int> OnPendingSkillChanged;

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

    private void Update()
    {
        if (SpawnedHero == null) return;
        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory))
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverUI()) return;

            if (TryRaycastGround(out Vector3 hitPoint))
            {
                if (PendingSkillIndex > 0)
                {
                    int skillToUse = PendingSkillIndex;
                    ClearPendingSkill();
                    SpawnedHero.ActivateSkill(skillToUse, hitPoint);
                }
                else if (moveOnLeftClickWhenIdle)
                {
                    SpawnedHero.MoveTo(hitPoint);
                }
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (PendingSkillIndex > 0)
            {
                ClearPendingSkill();
            }
            else if (!IsPointerOverUI() && TryRaycastGround(out Vector3 hitPoint))
            {
                SpawnedHero.MoveTo(hitPoint);
            }
        }
    }

    public void SpawnSelectedHero()
    {
        if (SpawnedHero != null)
        {
            Destroy(SpawnedHero.gameObject);
            SpawnedHero = null;
        }

        string selectedId = SaveSystem.Instance != null && !string.IsNullOrEmpty(SaveSystem.Instance.CurrentData.selectedHeroId)
            ? SaveSystem.Instance.CurrentData.selectedHeroId
            : "Commando";

        GameObject chosenPrefab = selectedId.Equals("Sniper", StringComparison.OrdinalIgnoreCase)
            ? sniperPrefab
            : commandoPrefab;

        if (chosenPrefab == null)
        {
            chosenPrefab = commandoPrefab != null ? commandoPrefab : sniperPrefab;
        }

        if (chosenPrefab == null)
        {
            Debug.LogWarning("No hero prefab assigned in HeroSpawner.");
            return;
        }

        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        GameObject heroObj = Instantiate(chosenPrefab, pos, rot);
        SpawnedHero = heroObj.GetComponent<HeroController>();

        ClearPendingSkill();
        OnHeroSpawned?.Invoke(SpawnedHero);
    }

    public void ArmSkill(int skillIndex)
    {
        if (SpawnedHero == null) return;
        if (!SpawnedHero.CanUseSkill(skillIndex)) return;

        // المهارات الفورية مثل التعزيز الذاتي يمكن تفعيلها مباشرة عند النقر على الزر
        if (SpawnedHero is CommandoHero && skillIndex == 2)
        {
            ClearPendingSkill();
            SpawnedHero.ActivateSkill(2, SpawnedHero.transform.position);
            return;
        }

        if (SpawnedHero is SniperHero && skillIndex == 3)
        {
            ClearPendingSkill();
            SpawnedHero.ActivateSkill(3, SpawnedHero.transform.position);
            return;
        }

        PendingSkillIndex = (PendingSkillIndex == skillIndex) ? 0 : skillIndex;
        OnPendingSkillChanged?.Invoke(PendingSkillIndex);
    }

    public void ClearPendingSkill()
    {
        if (PendingSkillIndex != 0)
        {
            PendingSkillIndex = 0;
            OnPendingSkillChanged?.Invoke(0);
        }
    }

    private bool TryRaycastGround(out Vector3 worldPoint)
    {
        worldPoint = Vector3.zero;
        Camera cam = Camera.main;
        if (cam == null) return false;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 250f, groundLayerMask))
        {
            // نتجنب تحريك البطل عند النقر مباشرة على عدو أو قاعدة بناء إذا أردت تركها للتفاعل
            if (hit.collider.GetComponent<BuildNode>() != null)
                return false;

            worldPoint = hit.point;
            return true;
        }

        return false;
    }

    private bool IsPointerOverUI()
    {
        if (DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition)) return true;
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (DIFINDERQuickControls.IsPointerOverControls(Input.GetTouch(i).position))
                return true;
        }

        if (EventSystem.current == null) return false;
        if (EventSystem.current.IsPointerOverGameObject()) return true;

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;
        }

        return false;
    }
}
