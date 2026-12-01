using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EnvironmentTheme
{
    Forest,
    Desert,
    SnowBase,
    AlienPlanet
}

[Serializable]
public class LevelDefinition
{
    public int levelIndex = 1;
    public string levelTitle = "Forest Outpost";
    public string sceneName = "Level1_Forest";
    public EnvironmentTheme theme = EnvironmentTheme.Forest;
    public int startingGold = 600;
    public int startingBaseHealth = 20;
    public int researchPointsReward = 1;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Levels Catalog")]
    public List<LevelDefinition> levels = new List<LevelDefinition>();
    public int currentLevelIndex = 1;

    [Header("Environment Lighting & Fog")]
    public Light directionalLight;
    public Color forestAmbientColor = new Color(0.35f, 0.50f, 0.35f);
    public Color desertAmbientColor = new Color(0.65f, 0.52f, 0.32f);
    public Color snowAmbientColor = new Color(0.55f, 0.65f, 0.78f);
    public Color alienAmbientColor = new Color(0.38f, 0.22f, 0.52f);

    public Color forestFogColor = new Color(0.45f, 0.62f, 0.48f);
    public Color desertFogColor = new Color(0.82f, 0.66f, 0.42f);
    public Color snowFogColor = new Color(0.75f, 0.85f, 0.94f);
    public Color alienFogColor = new Color(0.28f, 0.14f, 0.38f);

    public float fogDensity = 0.008f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }
    }

    private void Start()
    {
        LevelDefinition activeDef = GetLevelDefinition(currentLevelIndex);
        if (activeDef != null)
        {
            ApplyEnvironmentTheme(activeDef.theme);
            ApplyLevelStatsToGameManager(activeDef);
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        LevelDefinition matched = levels.Find(l => l.sceneName == scene.name);
        if (matched != null)
        {
            currentLevelIndex = matched.levelIndex;
            ApplyEnvironmentTheme(matched.theme);
            ApplyLevelStatsToGameManager(matched);
        }
    }

    public LevelDefinition GetLevelDefinition(int index)
    {
        return levels.Find(l => l.levelIndex == index);
    }

    public void LoadLevelByIndex(int levelIndex)
    {
        LevelDefinition def = GetLevelDefinition(levelIndex);
        if (def == null)
        {
            Debug.LogWarning($"LevelDefinition with index {levelIndex} not found.");
            return;
        }

        int highestUnlocked = SaveSystem.Instance != null
            ? SaveSystem.Instance.CurrentData.highestUnlockedLevel
            : 1;

        if (levelIndex > highestUnlocked)
        {
            Debug.Log($"Level {levelIndex} is still locked.");
            return;
        }

        currentLevelIndex = levelIndex;
        ApplyEnvironmentTheme(def.theme);

        if (!string.IsNullOrEmpty(def.sceneName))
        {
            SceneManager.LoadScene(def.sceneName);
        }
    }

    public void LoadNextLevel()
    {
        int nextIndex = currentLevelIndex + 1;
        LevelDefinition nextDef = GetLevelDefinition(nextIndex);
        if (nextDef != null)
        {
            LoadLevelByIndex(nextIndex);
        }
    }

    public void CompleteCurrentLevel()
    {
        LevelDefinition def = GetLevelDefinition(currentLevelIndex);
        string levelKey = def != null ? def.levelTitle : $"Level_{currentLevelIndex}";
        int rewardPoints = def != null ? Mathf.Max(1, def.researchPointsReward) : 1;

        if (SaveSystem.Instance != null)
        {
            PlayerSaveData data = SaveSystem.Instance.CurrentData;
            if (!data.completedLevels.Contains(levelKey))
            {
                data.completedLevels.Add(levelKey);

                if (ResearchManager.Instance != null)
                {
                    ResearchManager.Instance.AddResearchPoints(rewardPoints);
                }
                else
                {
                    data.researchPoints += rewardPoints;
                }
            }

            if (currentLevelIndex + 1 > data.highestUnlockedLevel)
            {
                data.highestUnlockedLevel = currentLevelIndex + 1;
            }

            SaveSystem.Instance.SaveGame();
        }
    }

    public void ApplyEnvironmentTheme(EnvironmentTheme theme)
    {
        RenderSettings.fog = true;
        RenderSettings.fogDensity = fogDensity;

        Color ambient;
        Color fog;
        Color lightColor;

        switch (theme)
        {
            case EnvironmentTheme.Forest:
                ambient = forestAmbientColor;
                fog = forestFogColor;
                lightColor = new Color(1f, 0.96f, 0.86f);
                break;

            case EnvironmentTheme.Desert:
                ambient = desertAmbientColor;
                fog = desertFogColor;
                lightColor = new Color(1f, 0.90f, 0.72f);
                break;

            case EnvironmentTheme.SnowBase:
                ambient = snowAmbientColor;
                fog = snowFogColor;
                lightColor = new Color(0.90f, 0.96f, 1f);
                break;

            case EnvironmentTheme.AlienPlanet:
            default:
                ambient = alienAmbientColor;
                fog = alienFogColor;
                lightColor = new Color(0.86f, 0.72f, 1f);
                break;
        }

        RenderSettings.ambientLight = ambient;
        RenderSettings.fogColor = fog;

        if (directionalLight != null)
        {
            directionalLight.color = lightColor;
        }
    }

    private void ApplyLevelStatsToGameManager(LevelDefinition def)
    {
        if (GameManager.Instance == null || def == null) return;

        float goldMult = ResearchManager.Instance != null
            ? ResearchManager.Instance.GetMultiplier(ResearchType.StartingGoldBoost)
            : 1f;

        float armorMult = ResearchManager.Instance != null
            ? ResearchManager.Instance.GetMultiplier(ResearchType.BaseFortressArmor)
            : 1f;

        GameManager.Instance.playerGold = Mathf.Max(50, Mathf.RoundToInt(def.startingGold * goldMult));
        GameManager.Instance.baseHealth = Mathf.Max(1, Mathf.RoundToInt(def.startingBaseHealth * armorMult));
    }
}
