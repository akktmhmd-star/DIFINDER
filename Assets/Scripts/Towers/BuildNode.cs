using UnityEngine;

public class BuildNode : MonoBehaviour
{
    [SerializeField] private Transform buildPoint;

    public Tower BuiltTower { get; private set; }

    private void OnMouseDown()
    {
        if (BuiltTower != null)
        {
            BuildManager.Instance?.SelectBuiltTower(BuiltTower);
            return;
        }

        if (BuildManager.Instance == null ||
            BuildManager.Instance.SelectedTowerPrefab == null ||
            GameManager.Instance == null)
            return;

        Tower prefab = BuildManager.Instance.SelectedTowerPrefab;
        int cost = prefab.BuildCost;
        if (!GameManager.Instance.SpendGold(cost))
            return;

        Transform point = buildPoint != null ? buildPoint : transform;
        Tower spawned = Instantiate(prefab, point.position, point.rotation, point);
        if (spawned == null)
        {
            GameManager.Instance.AddGold(cost);
            return;
        }

        BuiltTower = spawned;
        spawned.Initialize(this, cost);
        BuildManager.Instance.ClearSelectedTowerPrefab();
    }

    public void ClearNode()
    {
        BuiltTower = null;
    }

    public void ClearOccupiedTower()
    {
        ClearNode();
    }
}
