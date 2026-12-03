using System;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    public Tower SelectedTowerPrefab { get; private set; }
    public Tower SelectedPlacedTower { get; private set; }

    public event Action<Tower> OnPlacedTowerSelected;
    public event Action OnSelectionCleared;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SelectTowerPrefab(GameObject prefab)
    {
        SelectTowerToBuild(prefab != null ? prefab.GetComponent<Tower>() : null);
    }

    public void SelectTowerToBuild(Tower prefab)
    {
        SelectedTowerPrefab = prefab;
        SelectedPlacedTower = null;
        OnSelectionCleared?.Invoke();
    }

    public Tower GetSelectedTowerPrefab()
    {
        return SelectedTowerPrefab;
    }

    public void ClearSelectedTowerPrefab()
    {
        SelectedTowerPrefab = null;
    }

    public void SelectBuiltTower(Tower tower)
    {
        SelectedTowerPrefab = null;
        SelectedPlacedTower = tower;
        OnPlacedTowerSelected?.Invoke(tower);
    }

    public void DeselectPlacedTower()
    {
        SelectedPlacedTower = null;
        OnSelectionCleared?.Invoke();
    }
}
