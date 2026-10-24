using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Stores data needed to load new scene levels
public class LevelTransitionManager : MonoBehaviour
{
    public static LevelTransitionManager Instance { get; private set; }

    public LevelMode LevelMode { get; private set; }
    public LevelData LevelData;
    public LevelDesignDatabase AllLevels;
    public List<LevelData> SavedCreations;

    private void Awake()
    {
        // Singleton 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Keeps the entire GameObject this script is attached to alive across scenes
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        AllLevels.Init();
    }

    public void OnClickEnterSandboxMode()
    {
        LevelMode = LevelMode.Sandbox;
        LevelData = (LevelData)ScriptableObject.CreateInstance("LevelData");
        LevelData.InitSandboxLevelData();

        LoadNewGameScene();
    }

    public void OnClickEnterCampaignMode()
    {
        LevelMode = LevelMode.Campaign;
        LevelData = AllLevels.Levels.First(lvl => lvl.LevelCount == 1);

        LoadNewGameScene();
    }

    [ContextMenu("LoadSavedCreation")]
    public void TESTOnClickLoadLastSavedCreation()
    {
        if (SavedCreations.Count == 0)
        {
            return;
        }

        LevelMode = LevelMode.Journal;
        LevelData = SavedCreations.Last();
        LoadNewGameScene();
    }

    public void LoadJournalEntry(LevelData data)
    {
        LevelMode = LevelMode.Journal;
        LevelData = data;
        LoadNewGameScene();
    }

    // Progress to next level in campaign mode
    public void OnClickNextLevel()
    {
        int currentLevel = LevelData.LevelCount;
        LevelData = AllLevels.Levels.FirstOrDefault(lvl => lvl.LevelCount == currentLevel + 1);

        if (LevelData == null)
        {
            LevelData = (LevelData)ScriptableObject.CreateInstance("LevelData");
            LevelData.GenerateCampaignLevelData(currentLevel + 1);
        }

        LoadNewGameScene();
    }

    public void AddSavedCreation(LevelData saveData)
    {
        SavedCreations.Add(saveData);
    }

    public List<LevelData> GetSavedCreations()
    {
        return SavedCreations;
    }

    private void LoadNewGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }


}

public enum LevelMode
{
    Campaign,
    Sandbox,
    Journal,
}
