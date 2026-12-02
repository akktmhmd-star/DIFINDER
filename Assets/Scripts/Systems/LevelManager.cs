using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [System.Serializable]
    public struct LevelDefinition
    {
        public int levelIndex;
        public string levelTitle;
        public string sceneName;
        public string theme;
        public int startingGold;
        public int startingBaseHealth;
        public int researchPointsReward;
    }

    [SerializeField] private LevelDefinition[] levels;

    private int currentLevelIndex;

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

    public void LoadLevelByIndex(int index)
    {
        if (levels == null) return;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].levelIndex == index && !string.IsNullOrEmpty(levels[i].sceneName))
            {
                currentLevelIndex = index;
                SceneManager.LoadScene(levels[i].sceneName);
                return;
            }
        }
    }

    public void CompleteCurrentLevel()
    {
        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.UnlockLevelIndex(currentLevelIndex + 1);
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (levels == null) return;

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].levelIndex == currentLevelIndex && levels[i].sceneName == scene.name)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ConfigureLevel(
                        levels[i].startingGold,
                        levels[i].startingBaseHealth,
                        levels[i].researchPointsReward
                    );
                }
                break;
            }
        }
    }
}
