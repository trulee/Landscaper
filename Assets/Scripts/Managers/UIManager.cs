using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    void Awake()
    {
        // Enforce the Singleton rule: there can only ever be ONE TimeManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void OpenSelectedItemView(ItemParent item)
    {
        _selectedItemMenu.SetSelectedItem(item);
    }

}
