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
    public string sceneName = "DIFINDER_Arena";
    public EnvironmentTheme theme = EnvironmentTheme.Forest;
    [Min(0)] public int startingGold = 600;
    [Min(1)] public int startingBaseHealth = 20;
    [Min(0)] public int researchPointsReward = 1;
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

    [Min(0f)] public float fogDensity = 0.008f;

    private bool sceneConfigured;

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

    private void Start()
    {
        // Initial active scene loaded before this manager subscribed.
        ConfigureForScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }
    }

    private LevelDefinition FindLevel(int index)
    {
        if (levels == null)
            return null;

        return levels.Find(level => level != null && level.levelIndex == index);
    }

    public LevelDefinition GetLevelDefinition(int index)
    {
        return FindLevel(index);
    }

    public bool LoadLevelByIndex(int levelIndex)
    {
        LevelDefinition definition = FindLevel(levelIndex);
        if (definition == null || string.IsNullOrWhiteSpace(definition.sceneName))
            return false;

        int highestUnlocked = SaveSystem.Instance != null &&
                              SaveSystem.Instance.CurrentData != null
            ? SaveSystem.Instance.CurrentData.highestUnlockedLevel
            : 1;

        if (levelIndex > highestUnlocked)
        {
            Debug.Log($"Level {levelIndex} is still locked.", this);
            return false;
        }

        currentLevelIndex = levelIndex;
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.IsValid() && activeScene.name == definition.sceneName)
        {
            sceneConfigured = false;
            ConfigureForScene(activeScene);
            if (CampaignDirector.Instance != null &&
                !CampaignDirector.Instance.BeginMission(levelIndex))
                return false;

            WaveManager waveManager = FindObjectOfType<WaveManager>();
            if (waveManager != null)
                waveManager.BeginMission();
            return true;
        }

        sceneConfigured = false;
        SceneManager.LoadScene(definition.sceneName);
        return true;
    }

    public void LoadNextLevel()
    {
        if (LoadLevelByIndex(currentLevelIndex + 1))
            return;

        Debug.Log("No next unlocked level is configured.", this);
    }

    public void CompleteCurrentLevel()
    {
        LevelDefinition definition = FindLevel(currentLevelIndex);
        if (definition == null || SaveSystem.Instance == null)
        {
            Debug.LogWarning("Cannot complete level: level definition or SaveSystem is missing.", this);
            return;
        }

        SaveSystem.Instance.CompleteLevel(
            definition.levelIndex.ToString(),
            definition.levelIndex + 1,
            Mathf.Max(0, definition.researchPointsReward));
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ConfigureForScene(scene);
    }

    private void ConfigureForScene(Scene scene)
    {
        if (sceneConfigured || levels == null)
            return;

        LevelDefinition definition = levels.Find(level =>
            level != null && level.levelIndex == currentLevelIndex &&
            level.sceneName == scene.name);

        if (definition == null)
        {
            definition = levels.Find(level => level != null && level.sceneName == scene.name);
            if (definition != null)
                currentLevelIndex = definition.levelIndex;
        }

        if (definition == null)
            return;

        ApplyEnvironmentTheme(definition.theme);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ConfigureLevel(
                definition.startingGold,
                definition.startingBaseHealth);
        }

        sceneConfigured = true;
    }

    public void ApplyEnvironmentTheme(EnvironmentTheme theme)
    {
        RenderSettings.fog = true;
        RenderSettings.fogDensity = Mathf.Max(0f, fogDensity);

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
            directionalLight.color = lightColor;
    }
}
