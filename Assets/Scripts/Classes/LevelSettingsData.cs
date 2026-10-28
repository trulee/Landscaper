using System;

[Serializable]
public class LevelSettingData
{
    public bool GridOn = true;
    public int LightStyleIndex = 0;

    public LevelSettingData() { }
    public LevelSettingData(LevelSettingData og)
    {
        GridOn = og.GridOn;
        LightStyleIndex = og.LightStyleIndex;
    }
}