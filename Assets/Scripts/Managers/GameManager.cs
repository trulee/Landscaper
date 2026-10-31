using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int _levelsCompleted = 0;
    private LevelData _currentCampaignLevel; // Set when a new level is started, saves any changes made so far
    public LevelDesignDatabase AllLevels; // designed levels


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

    public LevelData GetOrGenCurrentCampaignLevelData()
    {
        if (_currentCampaignLevel == null)
        {
            // Get a copy of the next level design
            LevelData presetLevel = AllLevels.Levels.FirstOrDefault(lvl => lvl.LevelCount == GetCurrentLevel());
            _currentCampaignLevel = presetLevel == null ? null : presetLevel.GenDeepCopy();
        }
        if (_currentCampaignLevel == null)
        {
            // This is a new level that is getting generated for the first time
            _currentCampaignLevel = (LevelData)ScriptableObject.CreateInstance("LevelData");
            _currentCampaignLevel.GenerateCampaignLevelData(GetCurrentLevel());
        }

        return _currentCampaignLevel;
    }

    public LevelData GetLevelData(int num)
    {
        return AllLevels.Levels.FirstOrDefault(lvl => lvl.LevelCount == num);
    }

    public int GetCurrentLevel()
    {
        return _levelsCompleted + 1;
    }

    public void FinishLevel()
    {
        _levelsCompleted++;
        _currentCampaignLevel = null;
    }

}
