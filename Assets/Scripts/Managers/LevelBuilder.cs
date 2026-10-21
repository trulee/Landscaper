using UnityEngine;
using System;

[Serializable]
public class LevelBuilder : MonoBehaviour
{
    public LevelData _levelData;

    void Start()
    {
        LevelTransitionManager m = LevelTransitionManager.Instance;
        if (m == null)
        {
            _levelData = (LevelData)ScriptableObject.CreateInstance("LevelData");
            _levelData.InitSandboxLevelData();
            UIManager.Instance.SetLevelData(LevelMode.Sandbox, _levelData);

            return;
        }

        _levelData = m.LevelData;
        UIManager.Instance.SetLevelData(m.LevelMode, _levelData);
    }

    public void OnClickNextLevel()
    {
        LevelTransitionManager.Instance.OnClickNextLevel();
    }
}