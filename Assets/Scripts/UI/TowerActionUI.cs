using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerActionUI : MonoBehaviour
{
    [Header("Panel & Info Texts")]
    public GameObject actionPanel;
    public TMP_Text towerNameText;
    public TMP_Text towerLevelText;
    public TMP_Text upgradeCostText;
    public TMP_Text sellValueText;

    [Header("Buttons")]
    public Button upgradeButton;
    public Button sellButton;
    public Button closeButton;

    private Tower currentTower;

    private void Awake()
    {
        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(HandleUpgradeClicked);

        if (sellButton != null)
            sellButton.onClick.AddListener(HandleSellClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(HandleCloseClicked);

        SetSelectedTower(null);
    }

    private void OnEnable()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.OnPlacedTowerSelected += SetSelectedTower;
        }
    }

    private void OnDisable()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.OnPlacedTowerSelected -= SetSelectedTower;
        }

        UnsubscribeTowerEvents();
    }

    public void SetSelectedTower(Tower tower)
    {
        UnsubscribeTowerEvents();
        currentTower = tower;

        if (currentTower == null)
        {
            if (actionPanel != null) actionPanel.SetActive(false);
            return;
        }

        currentTower.OnTowerUpdated += RefreshUI;
        if (actionPanel != null) actionPanel.SetActive(true);
        RefreshUI(currentTower);
    }

    private void RefreshUI(Tower tower)
    {
        if (tower == null)
        {
            SetSelectedTower(null);
            return;
        }

        if (towerNameText != null)
            towerNameText.text = tower.towerName;

        if (towerLevelText != null)
            towerLevelText.text = $"Lv.{tower.CurrentLevel}/{tower.maxLevel}";

        int sellVal = tower.GetSellValue();
        if (sellValueText != null)
            sellValueText.text = $"Sell: +{sellVal}G";

        bool canUpgrade = tower.CanUpgrade();
        int upgradeCost = tower.GetUpgradeCost();

        if (upgradeCostText != null)
            upgradeCostText.text = canUpgrade ? $"Upgrade: {upgradeCost}G" : "MAX LVL";

        if (upgradeButton != null)
        {
            bool hasGold = GameManager.Instance != null && GameManager.Instance.playerGold >= upgradeCost;
            upgradeButton.interactable = canUpgrade && hasGold;
        }
    }

    private void HandleUpgradeClicked()
    {
        if (currentTower == null) return;
        if (currentTower.TryUpgrade())
        {
            RefreshUI(currentTower);
        }
    }

    private void HandleSellClicked()
    {
        if (currentTower == null) return;
        Tower toSell = currentTower;
        SetSelectedTower(null);
        toSell.SellTower();
    }

    private void HandleCloseClicked()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.DeselectPlacedTower();
        }
        SetSelectedTower(null);
    }

    private void UnsubscribeTowerEvents()
    {
        if (currentTower != null)
        {
            currentTower.OnTowerUpdated -= RefreshUI;
        }
    }
}
