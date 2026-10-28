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

    public void OnClickDelete()
    {
        // TODO show confirmation first
        LevelTransitionManager.Instance.DeleteSavedCreation(_levelData);
        // I prob have to also delete the image from wherever it's stored

        Destroy(gameObject);

    }
}
