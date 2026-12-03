using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EnvironmentTheme
{
    Forest,
    Desert,
    Snow,
    Volcanic
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Serializable]
    public class LevelDefinition
    {
        public int levelIndex = 1;
        public string levelTitle = "New Level";
        public string sceneName = "DIFINDER_Arena";
        public EnvironmentTheme theme = EnvironmentTheme.Forest;
        [Min(0)] public int startingGold = 500;
        [Min(1)] public int startingBaseHealth = 20;
        [Min(0)] public int researchPointsReward = 1;
    }

    [SerializeField] private LevelDefinition[] levels = Array.Empty<LevelDefinition>();
    [SerializeField] private int currentLevelIndex = 1;

    private LevelDefinition currentLevel;
    private bool sceneConfigured;

    public int CurrentLevelIndex => currentLevelIndex;
    public LevelDefinition CurrentLevel => currentLevel;
    public int TotalLevels => levels != null ? levels.Length : 0;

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
        // The initial scene is already loaded before this persistent manager subscribes.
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

    public bool LoadLevelByIndex(int index)
    {
        LevelDefinition definition = FindLevel(index);
        if (definition == null || string.IsNullOrWhiteSpace(definition.sceneName))
            return false;

        if (SaveSystem.Instance != null &&
            index > SaveSystem.Instance.CurrentData.highestUnlockedLevel)
            return false;

        currentLevelIndex = definition.levelIndex;
        sceneConfigured = false;
        SceneManager.LoadScene(definition.sceneName);
        return true;
    }

    public bool LoadNextLevel()
    {
        if (levels == null)
            return false;

        int nextIndex = int.MaxValue;
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null || levels[i].levelIndex <= currentLevelIndex)
                continue;

            if (levels[i].levelIndex < nextIndex)
                nextIndex = levels[i].levelIndex;
        }

        return nextIndex != int.MaxValue && LoadLevelByIndex(nextIndex);
    }

    public void CompleteCurrentLevel()
    {
        if (currentLevel == null || SaveSystem.Instance == null)
            return;

        string levelId = currentLevel.levelIndex.ToString();
        SaveSystem.Instance.CompleteLevel(
            levelId,
            currentLevel.levelIndex + 1,
            Mathf.Max(0, currentLevel.researchPointsReward));
    }

    private LevelDefinition FindLevel(int index)
    {
        if (levels == null)
            return null;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] != null && levels[i].levelIndex == index)
                return levels[i];
        }

        return null;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ConfigureForScene(scene);
    }

    private void ConfigureForScene(Scene scene)
    {
        if (sceneConfigured)
            return;

        LevelDefinition definition = FindLevel(currentLevelIndex);
        if (definition == null && levels != null)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] != null && levels[i].sceneName == scene.name)
                {
                    definition = levels[i];
                    currentLevelIndex = definition.levelIndex;
                    break;
                }
            }
        }

        if (definition == null || definition.sceneName != scene.name)
            return;

        currentLevel = definition;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ConfigureLevel(
                definition.startingGold,
                definition.startingBaseHealth);
        }

        sceneConfigured = true;
    }
}
