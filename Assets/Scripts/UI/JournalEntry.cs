using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JournalEntry : MonoBehaviour
{
    [SerializeField] TMP_Text labelText;
    [SerializeField] Image image;
    public LevelData _levelData;

    public void SetData(LevelData data)
    {
        _levelData = data;
        labelText.text = $"Level {data.LevelCount}";
    }

    public void OnClick()
    {
        LevelTransitionManager.Instance.LoadJournalEntry(_levelData);
    }
}
