using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerSelectionUI : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public GameObject machineGunTowerPrefab;
    public GameObject rocketTowerPrefab;
    public GameObject laserTowerPrefab;
    public GameObject iceTowerPrefab;

    [Header("Buttons")]
    public Button machineGunButton;
    public Button rocketButton;
    public Button laserButton;
    public Button iceButton;

    [Header("Optional Cost Labels")]
    public TMP_Text machineGunCostText;
    public TMP_Text rocketCostText;
    public TMP_Text laserCostText;
    public TMP_Text iceCostText;

    private void Awake()
    {
        if (machineGunButton != null)
            machineGunButton.onClick.AddListener(() => SelectTower(machineGunTowerPrefab));

        if (rocketButton != null)
            rocketButton.onClick.AddListener(() => SelectTower(rocketTowerPrefab));

        if (laserButton != null)
            laserButton.onClick.AddListener(() => SelectTower(laserTowerPrefab));

        if (iceButton != null)
            iceButton.onClick.AddListener(() => SelectTower(iceTowerPrefab));

        RefreshCostLabels();
    }

    public void SelectTower(GameObject towerPrefab)
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SelectTowerPrefab(towerPrefab);
        }
    }

    public void ClearSelection()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.ClearSelectedTowerPrefab();
        }
    }

    public void RefreshCostLabels()
    {
        SetCostText(machineGunTowerPrefab, machineGunCostText);
        SetCostText(rocketTowerPrefab, rocketCostText);
        SetCostText(laserTowerPrefab, laserCostText);
        SetCostText(iceTowerPrefab, iceCostText);
    }

    private void SetCostText(GameObject prefab, TMP_Text label)
    {
        if (label == null) return;
        if (prefab == null)
        {
            label.text = "-";
            return;
        }

        Tower towerComp = prefab.GetComponent<Tower>();
        label.text = towerComp != null ? $"{towerComp.baseCost}G" : "-";
    }
}
