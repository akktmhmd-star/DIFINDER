using System;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public event Action<GameObject> OnTowerPrefabSelected;
    public event Action<Tower> OnPlacedTowerSelected;

    private GameObject selectedTowerPrefab;
    public Tower SelectedPlacedTower { get; private set; }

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

    public void SelectTowerPrefab(GameObject towerPrefab)
    {
        selectedTowerPrefab = towerPrefab;
        DeselectPlacedTower();
        OnTowerPrefabSelected?.Invoke(selectedTowerPrefab);
    }

    public GameObject GetSelectedTowerPrefab()
    {
        return selectedTowerPrefab;
    }

    public void ClearSelectedTowerPrefab()
    {
        selectedTowerPrefab = null;
        OnTowerPrefabSelected?.Invoke(null);
    }

    public void SelectPlacedTower(Tower tower)
    {
        selectedTowerPrefab = null;
        SelectedPlacedTower = tower;
        OnPlacedTowerSelected?.Invoke(SelectedPlacedTower);
    }

    public void DeselectPlacedTower()
    {
        SelectedPlacedTower = null;
        OnPlacedTowerSelected?.Invoke(null);
    }
}
