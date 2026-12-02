using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [SerializeField] private TowerActionUI towerActionUI;

    public Tower SelectedTowerPrefab { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (towerActionUI == null)
        {
            towerActionUI = FindFirstObjectByType<TowerActionUI>();
        }
    }

    public void SelectTowerToBuild(Tower prefab)
    {
        SelectedTowerPrefab = prefab;
        if (towerActionUI != null)
        {
            towerActionUI.Hide();
        }
    }

    public void ClearSelectedTowerPrefab()
    {
        SelectedTowerPrefab = null;
    }

    public void SelectBuiltTower(Tower tower)
    {
        SelectedTowerPrefab = null;
        if (towerActionUI != null)
        {
            towerActionUI.Show(tower);
        }
    }
}
