using UnityEngine;

public class DIFINDERQuickControls : MonoBehaviour
{
    private static readonly Rect QuickControlsBounds = new Rect(12f, 12f, 270f, 455f);

    public static bool IsPointerOverControls(Vector2 screenPosition)
    {
        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return QuickControlsBounds.Contains(guiPosition);
    }

    private BuildManager buildManager;
    private WaveManager waveManager;
    private GameManager gameManager;
    private HeroSpawner heroSpawner;
    private ResearchManager researchManager;
    private GameObject[] towerPrefabs;
    private string[] towerNames = { "Machine Gun", "Ice", "Rocket", "Laser" };

    private void Start()
    {
        buildManager = BuildManager.Instance;
        waveManager = FindFirstObjectByType<WaveManager>();
        gameManager = GameManager.Instance;
        heroSpawner = HeroSpawner.Instance;
        researchManager = ResearchManager.Instance;
        towerPrefabs = new GameObject[]
        {
            Resources.Load<GameObject>("DIFINDER/Towers/MachineGunTower"),
            Resources.Load<GameObject>("DIFINDER/Towers/IceTower"),
            Resources.Load<GameObject>("DIFINDER/Towers/RocketTower"),
            Resources.Load<GameObject>("DIFINDER/Towers/LaserTower")
        };
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 270, 455), "DIFINDER - Guardian 3D");
        if (gameManager != null)
        {
            GUI.Label(new Rect(24, 42, 240, 22), "Gold: " + gameManager.playerGold);
            GUI.Label(new Rect(24, 64, 240, 22), "Energy: " + gameManager.playerEnergy);
            GUI.Label(new Rect(24, 86, 240, 22), "Base HP: " + gameManager.baseHealth);
        }

        for (int i = 0; i < towerNames.Length; i++)
        {
            int row = i / 2;
            int col = i % 2;
            if (towerPrefabs != null && i < towerPrefabs.Length &&
                GUI.Button(new Rect(24 + col * 116, 112 + row * 28, 108, 24), towerNames[i]))
            {
                if (buildManager != null && towerPrefabs[i] != null)
                    buildManager.SelectTowerPrefab(towerPrefabs[i]);
            }
        }

        if (waveManager != null)
        {
            GUI.Label(new Rect(12, 190, 260, 22),
                "Wave: " + waveManager.CurrentWave + "/" + waveManager.TotalWaves +
                " | Enemies: " + waveManager.ActiveEnemyCount);
            GUI.enabled = !waveManager.IsWaveActive &&
                          waveManager.CurrentWave < waveManager.TotalWaves &&
                          (gameManager == null || (!gameManager.IsGameOver && !gameManager.IsVictory));
            if (GUI.Button(new Rect(12, 216, 130, 30), "Start Next Wave"))
                waveManager.StartNextWave();
            GUI.enabled = true;
        }

        if (heroSpawner != null && SaveSystem.Instance != null)
        {
            GUI.Label(new Rect(12, 252, 260, 22), "Select Hero:");
            if (GUI.Button(new Rect(12, 276, 126, 28), "Commando"))
            {
                SaveSystem.Instance.CurrentData.selectedHeroId = "Commando";
                SaveSystem.Instance.SaveGame();
                heroSpawner.SpawnSelectedHero();
            }

            if (GUI.Button(new Rect(144, 276, 126, 28), "Sniper"))
            {
                SaveSystem.Instance.CurrentData.selectedHeroId = "Sniper";
                SaveSystem.Instance.SaveGame();
                heroSpawner.SpawnSelectedHero();
            }
        }

        if (researchManager != null && SaveSystem.Instance != null &&
            SaveSystem.Instance.CurrentData != null)
        {
            int points = SaveSystem.Instance.CurrentData.researchPoints;
            GUI.Label(new Rect(12, 312, 260, 22), "Research Points: " + points);

            ResearchType[] researchTypes =
            {
                ResearchType.DamageBoost,
                ResearchType.RangeBoost,
                ResearchType.HeroSkillBoost,
                ResearchType.StartingGoldBoost,
                ResearchType.BaseFortressArmor
            };
            string[] researchLabels =
            {
                "Tower Damage",
                "Tower Range",
                "Hero Skills",
                "Starting Gold",
                "Fortress Armor"
            };

            for (int i = 0; i < researchTypes.Length; i++)
            {
                int row = i / 2;
                int col = i % 2;
                ResearchType type = researchTypes[i];
                string label = researchLabels[i];
                int level = researchManager.GetLevel(type);
                int cost = researchManager.GetUpgradeCost(type);
                bool canUpgrade = researchManager.CanUpgrade(type);

                GUI.enabled = canUpgrade;
                string buttonText = label + " " + level + "/5";
                if (GUI.Button(new Rect(12 + col * 132, 338 + row * 28, 126, 24), buttonText))
                    researchManager.TryUpgradeResearch(type);
                GUI.enabled = true;

                GUI.Label(new Rect(12 + col * 132, 362 + row * 28, 126, 18),
                    canUpgrade ? "Cost: " + cost : (level >= 5 ? "MAX" : "Need points"));
            }
        }

        if (gameManager != null && gameManager.IsGameOver)
            GUI.Box(new Rect(Screen.width / 2 - 100, 20, 200, 42), "BASE DESTROYED");
        else if (gameManager != null && gameManager.IsVictory)
            GUI.Box(new Rect(Screen.width / 2 - 100, 20, 200, 42), "VICTORY!");
    }
}

public static class DIFINDERSceneReferences
{
    public static GameObject[] TowerPrefabs;
}
