using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ResearchProgressEntry
{
    public ResearchType researchType;
    public int level;

    // Legacy field retained only to migrate saves written by the previous string-ID schema.
    public string id;
}

[Serializable]
public class PlayerSaveData
{
    public string selectedHeroId = "Commando";
    public int highestUnlockedLevel = 1;

    // Legacy fields from the earlier save format.
    public string selectedHero;
    public int unlockedLevelIndex;
    public int researchPoints = 0;
    public List<string> completedLevels = new List<string>();
    public List<ResearchProgressEntry> researchLevels = new List<ResearchProgressEntry>();
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private const string SaveFileName = "fortress_guardian_save.json";

    public PlayerSaveData CurrentData { get; private set; } = new PlayerSaveData();

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadGame();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SaveGame()
    {
        if (CurrentData == null)
            CurrentData = new PlayerSaveData();

        Sanitize(CurrentData);

        try
        {
            string json = JsonUtility.ToJson(CurrentData, true);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to save game data: {ex.Message}", this);
        }
    }

    public void LoadGame()
    {
        if (!File.Exists(SaveFilePath))
        {
            CurrentData = new PlayerSaveData();
            SaveGame();
            return;
        }

        try
        {
            string json = File.ReadAllText(SaveFilePath);
            PlayerSaveData loaded = JsonUtility.FromJson<PlayerSaveData>(json);
            CurrentData = loaded ?? new PlayerSaveData();
            Sanitize(CurrentData);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to load save data, resetting to default: {ex.Message}", this);
            CurrentData = new PlayerSaveData();
        }
    }

    private static void Sanitize(PlayerSaveData data)
    {
        if (data.completedLevels == null)
            data.completedLevels = new List<string>();

        if (data.researchLevels == null)
            data.researchLevels = new List<ResearchProgressEntry>();

        // Migrate the previous zero-based unlock index and selected-hero field.
        if (data.unlockedLevelIndex > 0)
            data.highestUnlockedLevel = (int)Math.Min(int.MaxValue, Math.Max(data.highestUnlockedLevel, (long)data.unlockedLevelIndex + 1L));

        data.highestUnlockedLevel = Mathf.Max(1, data.highestUnlockedLevel);
        data.researchPoints = Mathf.Max(0, data.researchPoints);

        if (data.selectedHero == "Sniper")
            data.selectedHeroId = "Sniper";
        else if (data.selectedHero == "Commando" && string.IsNullOrWhiteSpace(data.selectedHeroId))
            data.selectedHeroId = "Commando";

        if (data.selectedHeroId != "Commando" && data.selectedHeroId != "Sniper")
            data.selectedHeroId = "Commando";

        data.selectedHero = null;
        data.unlockedLevelIndex = 0;

        data.completedLevels.RemoveAll(string.IsNullOrWhiteSpace);

        for (int i = data.researchLevels.Count - 1; i >= 0; i--)
        {
            ResearchProgressEntry entry = data.researchLevels[i];
            if (entry == null)
            {
                data.researchLevels.RemoveAt(i);
                continue;
            }

            entry.level = Mathf.Max(0, entry.level);

            if (!string.IsNullOrWhiteSpace(entry.id))
            {
                if (!Enum.TryParse(entry.id, true, out ResearchType legacyType) ||
                    !Enum.IsDefined(typeof(ResearchType), legacyType))
                {
                    data.researchLevels.RemoveAt(i);
                    continue;
                }

                entry.researchType = legacyType;
                entry.id = null;
            }

            // Keep one entry per research type; the earliest valid entry wins.
            for (int j = 0; j < i; j++)
            {
                if (data.researchLevels[j] != null &&
                    data.researchLevels[j].researchType == entry.researchType)
                {
                    data.researchLevels.RemoveAt(i);
                    break;
                }
            }
        }
    }

    public void CompleteLevel(string levelId, int nextUnlockedLevel, int researchPointReward)
    {
        if (string.IsNullOrWhiteSpace(levelId))
            return;

        if (CurrentData == null)
            CurrentData = new PlayerSaveData();

        if (CurrentData.completedLevels == null)
            CurrentData.completedLevels = new List<string>();

        // A repeated victory callback or scene reload must not grant the reward twice.
        if (CurrentData.completedLevels.Contains(levelId))
            return;

        CurrentData.completedLevels.Add(levelId);
        CurrentData.highestUnlockedLevel = Mathf.Max(
            CurrentData.highestUnlockedLevel,
            Mathf.Max(1, nextUnlockedLevel));
        CurrentData.researchPoints = (int)Math.Min(
            int.MaxValue,
            (long)Mathf.Max(0, CurrentData.researchPoints) + Mathf.Max(0, researchPointReward));
        SaveGame();
    }

    public void UnlockLevelIndex(int levelIndex)
    {
        if (CurrentData == null)
            CurrentData = new PlayerSaveData();

        CurrentData.highestUnlockedLevel = Mathf.Max(
            CurrentData.highestUnlockedLevel,
            Mathf.Max(1, levelIndex));
        SaveGame();
    }

    public void ResetSaveData()
    {
        CurrentData = new PlayerSaveData();
        SaveGame();
    }

    public int GetResearchLevel(ResearchType type)
    {
        if (CurrentData == null || CurrentData.researchLevels == null)
            return 0;

        for (int i = 0; i < CurrentData.researchLevels.Count; i++)
        {
            ResearchProgressEntry entry = CurrentData.researchLevels[i];
            if (entry != null && entry.researchType == type)
                return Mathf.Max(0, entry.level);
        }

        return 0;
    }

    public void SetResearchLevel(ResearchType type, int newLevel)
    {
        if (CurrentData == null)
            CurrentData = new PlayerSaveData();

        if (CurrentData.researchLevels == null)
            CurrentData.researchLevels = new List<ResearchProgressEntry>();

        int clampedLevel = Mathf.Max(0, newLevel);

        for (int i = 0; i < CurrentData.researchLevels.Count; i++)
        {
            ResearchProgressEntry entry = CurrentData.researchLevels[i];
            if (entry != null && entry.researchType == type)
            {
                entry.level = clampedLevel;
                SaveGame();
                return;
            }
        }

        CurrentData.researchLevels.Add(new ResearchProgressEntry
        {
            researchType = type,
            level = clampedLevel
        });

        SaveGame();
    }
}
