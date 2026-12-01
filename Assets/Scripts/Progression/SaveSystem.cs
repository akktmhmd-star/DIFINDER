using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ResearchProgressEntry
{
    public ResearchType researchType;
    public int level;
}

[Serializable]
public class PlayerSaveData
{
    public string selectedHeroId = "Commando";
    public int highestUnlockedLevel = 1;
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

    public void SaveGame()
    {
        if (CurrentData == null)
        {
            CurrentData = new PlayerSaveData();
        }

        try
        {
            string json = JsonUtility.ToJson(CurrentData, true);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to save game data: {ex.Message}");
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

            if (loaded == null)
            {
                CurrentData = new PlayerSaveData();
            }
            else
            {
                if (loaded.completedLevels == null)
                    loaded.completedLevels = new List<string>();

                if (loaded.researchLevels == null)
                    loaded.researchLevels = new List<ResearchProgressEntry>();

                if (loaded.highestUnlockedLevel < 1)
                    loaded.highestUnlockedLevel = 1;

                if (string.IsNullOrEmpty(loaded.selectedHeroId))
                    loaded.selectedHeroId = "Commando";

                CurrentData = loaded;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to load save data, resetting to default: {ex.Message}");
            CurrentData = new PlayerSaveData();
        }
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
            if (CurrentData.researchLevels[i].researchType == type)
            {
                return Mathf.Max(0, CurrentData.researchLevels[i].level);
            }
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
            if (CurrentData.researchLevels[i].researchType == type)
            {
                CurrentData.researchLevels[i].level = clampedLevel;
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
