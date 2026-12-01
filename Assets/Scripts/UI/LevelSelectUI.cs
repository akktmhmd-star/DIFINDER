using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class LevelButtonEntry
{
    public int levelIndex = 1;
    public Button button;
    public TMP_Text labelText;
    public GameObject lockOverlay;
}

public class LevelSelectUI : MonoBehaviour
{
    [Header("Level Buttons")]
    public List<LevelButtonEntry> levelButtons = new List<LevelButtonEntry>();

    private void OnEnable()
    {
        RefreshLevels();
    }

    public void RefreshLevels()
    {
        int highestUnlocked = SaveSystem.Instance != null
            ? Mathf.Max(1, SaveSystem.Instance.CurrentData.highestUnlockedLevel)
            : 1;

        for (int i = 0; i < levelButtons.Count; i++)
        {
            LevelButtonEntry entry = levelButtons[i];
            if (entry == null) continue;

            int targetIndex = entry.levelIndex;
            bool isUnlocked = targetIndex <= highestUnlocked;

            LevelDefinition def = LevelManager.Instance != null
                ? LevelManager.Instance.GetLevelDefinition(targetIndex)
                : null;

            if (entry.labelText != null)
            {
                string title = def != null && !string.IsNullOrEmpty(def.levelTitle)
                    ? def.levelTitle
                    : $"Level {targetIndex}";
                entry.labelText.text = $"{targetIndex}. {title}";
            }

            if (entry.lockOverlay != null)
            {
                entry.lockOverlay.SetActive(!isUnlocked);
            }

            if (entry.button != null)
            {
                entry.button.interactable = isUnlocked;
                entry.button.onClick.RemoveAllListeners();

                int capturedIndex = targetIndex;
                entry.button.onClick.AddListener(() => SelectLevel(capturedIndex));
            }
        }
    }

    public void SelectLevel(int levelIndex)
    {
        Time.timeScale = 1f;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadLevelByIndex(levelIndex);
        }
    }
}
