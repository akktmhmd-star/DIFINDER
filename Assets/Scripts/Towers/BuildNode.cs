using UnityEngine;

public class BuildNode : MonoBehaviour
{
    [SerializeField] private Transform buildPoint;

    public Tower BuiltTower { get; private set; }

    private void OnMouseDown()
    {
        if (BuiltTower != null)
        {
            if (BuildManager.Instance != null)
            {
                BuildManager.Instance.SelectBuiltTower(BuiltTower);
            }
            return;
        }

        if (BuildManager.Instance == null || BuildManager.Instance.SelectedTowerPrefab == null) return;
        Tower prefab = BuildManager.Instance.SelectedTowerPrefab;

        if (GameManager.Instance == null || !GameManager.Instance.SpendGold(prefab.BuildCost)) return;

        Transform parent = buildPoint != null ? buildPoint : transform;
        Tower spawned = Instantiate(prefab, parent.position, parent.rotation, parent);
        BuiltTower = spawned;
        BuildManager.Instance.ClearSelectedTowerPrefab();
    }

    public void ClearOccupiedTower()
    {
        BuiltTower = null;
    }
}
