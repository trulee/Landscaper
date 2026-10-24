using UnityEngine;

public class JournalView : MonoBehaviour
{
    [SerializeField] GameObject ContentContainer;
    [SerializeField] GameObject JournalEntryPrefab;

    void Start()
    {
        // Rebuild this component when the scene loads
        foreach (LevelData data in LevelTransitionManager.Instance.GetSavedCreations())
        {
            AddJournalEntry(data);
        }
    }

    public void AddJournalEntry(LevelData data)
    {
        Instantiate(JournalEntryPrefab, ContentContainer.transform).GetComponent<JournalEntry>().SetData(data);
    }
}
