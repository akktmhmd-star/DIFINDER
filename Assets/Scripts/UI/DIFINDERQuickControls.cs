using UnityEngine;

public class DIFINDERQuickControls : MonoBehaviour
{
    private BuildManager buildManager;
    private WaveManager waveManager;
    private GameManager gameManager;
    private HeroSpawner heroSpawner;
    private GameObject[] towerPrefabs;
    private string[] towerNames = { "Machine Gun", "Ice", "Rocket", "Laser" };

    private void Start()
    {
        buildManager = BuildManager.Instance;
        waveManager = FindFirstObjectByType<WaveManager>();
        gameManager = GameManager.Instance;
        heroSpawner = HeroSpawner.Instance;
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
        GUI.Box(new Rect(12, 12, 270, 170), "DIFINDER - Guardian 3D");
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
