using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    [Serializable]
    public struct ResearchEntry
    {
        public string id;
        public int level;
    }

    [Serializable]
    public class SaveData
    {
        public string selectedHero = "Commando";
        public int unlockedLevelIndex = 0;
        public int researchPoints = 3;
        public List<ResearchEntry> researchLevels = new List<ResearchEntry>();
    }

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "fortress_guardian_save.json");
    public SaveData CurrentSave { get; private set; }

    public string SelectedHero => CurrentSave != null ? CurrentSave.selectedHero : "Commando";
    public int UnlockedLevelIndex => CurrentSave != null ? CurrentSave.unlockedLevelIndex : 0;
    public int ResearchPoints => CurrentSave != null ? CurrentSave.researchPoints : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Load()
    {
        if (File.Exists(SaveFilePath))
        {
            try
            {
                string json = File.ReadAllText(SaveFilePath);
                CurrentSave = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                return;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Load failed, creating new save: {ex.Message}");
            }
        }

        CurrentSave = new SaveData();
        Save();
    }

    public void Save()
    {
        if (CurrentSave == null) CurrentSave = new SaveData();
        try
        {
            string json = JsonUtility.ToJson(CurrentSave, true);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SaveSystem] Save failed: {ex.Message}");
        }
    }

    public void SetSelectedHero(string heroId)
    {
        if (CurrentSave == null) return;
        CurrentSave.selectedHero = string.IsNullOrEmpty(heroId) ? "Commando" : heroId;
        Save();
    }

    public void UnlockLevelIndex(int nextIndex)
    {
        if (CurrentSave == null) return;
        if (nextIndex > CurrentSave.unlockedLevelIndex)
        {
            CurrentSave.unlockedLevelIndex = nextIndex;
            Save();
        }
    }

    public void SetResearchPoints(int points)
    {
        if (CurrentSave == null) return;
        CurrentSave.researchPoints = Mathf.Max(0, points);
        Save();
    }

    public int GetResearchLevel(string nodeId)
    {
        if (CurrentSave == null || string.IsNullOrEmpty(nodeId)) return 0;
        for (int i = 0; i < CurrentSave.researchLevels.Count; i++)
        {
            if (CurrentSave.researchLevels[i].id == nodeId)
                return CurrentSave.researchLevels[i].level;
        }
        return 0;
    }

    public void SetResearchLevel(string nodeId, int level)
    {
        if (CurrentSave == null || string.IsNullOrEmpty(nodeId)) return;
        for (int i = 0; i < CurrentSave.researchLevels.Count; i++)
        {
            if (CurrentSave.researchLevels[i].id == nodeId)
            {
                ResearchEntry updated = CurrentSave.researchLevels[i];
                updated.level = Mathf.Max(0, level);
                CurrentSave.researchLevels[i] = updated;
                Save();
                return;
            }
        }

        CurrentSave.researchLevels.Add(new ResearchEntry { id = nodeId, level = Mathf.Max(0, level) });
        Save();
    }
}
