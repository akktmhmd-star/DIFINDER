using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class BuildNode : MonoBehaviour
{
    [Header("Placement Settings")]
    public Vector3 buildOffset = Vector3.zero;
    public bool deselectPrefabAfterBuild = false;

    public bool IsOccupied { get; private set; }
    public Tower BuiltTower { get; private set; }

    private void OnMouseDown()
    {
        if (DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition))
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory))
            return;

        if (BuildManager.Instance == null || GameManager.Instance == null)
            return;

        if (IsOccupied && BuiltTower != null)
        {
            BuildManager.Instance.SelectPlacedTower(BuiltTower);
            return;
        }

        GameObject towerPrefab = BuildManager.Instance.GetSelectedTowerPrefab();
        if (towerPrefab == null)
            return;

        Tower towerTemplate = towerPrefab.GetComponent<Tower>();
        if (towerTemplate == null)
        {
            Debug.LogWarning($"Prefab '{towerPrefab.name}' is missing a Tower component.");
            return;
        }

        int cost = towerTemplate.baseCost;
        if (!GameManager.Instance.SpendGold(cost))
        {
            Debug.Log("Not enough gold to build tower.");
            return;
        }

        GameObject spawnedObj = Instantiate(towerPrefab, transform.position + buildOffset, Quaternion.identity);
        BuiltTower = spawnedObj.GetComponent<Tower>();
        if (BuiltTower != null)
        {
            BuiltTower.Initialize(this, cost);
        }

        IsOccupied = true;

        if (deselectPrefabAfterBuild)
        {
            BuildManager.Instance.ClearSelectedTowerPrefab();
        }
    }

    public void ClearNode()
    {
        IsOccupied = false;
        BuiltTower = null;
    }
}
