using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public string CustomName; // Player can save and name sandbox creations and journal levels
    public int LengthX;
    public int LengthZ;
    public int LevelCount; // 0 if sandbox mode.
    public LevelSettingData levelSettings; // saved settings from if the level was completed before 
    public List<ItemSaveData> Items;
    public List<ItemSaveData> Paths;
    public List<ItemSaveData> Walls;
    public Climate LevelClimate;
    public List<Style> LevelStyles;
    // public List<LevelGoalBase> Goals;

    public void InitSandboxLevelData()
    {
        LengthX = 20;
        LengthZ = 20;
        LevelCount = 0;
        Items = new();
        Paths = new();
        Walls = new();
        // Goals = new();
        CustomName = "";
        levelSettings = new LevelSettingData();
    }

    // Randomize new valid level
    public void GenerateCampaignLevelData(int levelCount)
    {
        LengthX = 20;
        LengthZ = 20;
        LevelCount = levelCount;
        Items = new();
        Paths = new();
        Walls = new();

        // Goals = new();
        CustomName = "";
        levelSettings = new LevelSettingData();
    }

    // Doesn't copy items
    public LevelData GenDeepCopy()
    {
        LevelData copy = (LevelData)CreateInstance("LevelData");
        copy.CustomName = CustomName;
        copy.LengthX = LengthX;
        copy.LengthZ = LengthZ;
        copy.LevelCount = LevelCount;

        copy.levelSettings = new LevelSettingData(levelSettings);
        copy.LevelClimate = LevelClimate;
        copy.LevelStyles = LevelStyles;

        copy.Items = new();
        copy.Paths = new();
        Walls = new();

        return copy;
    }
}