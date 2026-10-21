using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDesignDatabase", menuName = "Scriptable Objects/LevelDesignDatabase")]
public class LevelDesignDatabase : ScriptableObject
{
    public List<LevelData> Levels; // ordered list of designed levels

    public void Init()
    {
        Levels = Resources.LoadAll<LevelData>("Levels").ToList();

    }
}
