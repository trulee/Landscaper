using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    [SerializeField] private TMP_Text _gameModeText;
    [SerializeField] private TMP_Text _levelCountText;
    [SerializeField] private GameObject _nextLevelButton;
    [SerializeField] private Toggle _gridToggle;

    public Material PreviewMaterialValid;
    public Material PreviewMaterialInvalid;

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

    public void SetLevelData(LevelMode mode, LevelData levelData)
    {
        _gameModeText.text = mode.ToString();
        _levelCountText.text = levelData.LevelCount.ToString();
        _levelCountText.gameObject.SetActive(levelData.LevelCount > 0);
        _nextLevelButton.SetActive(mode == LevelMode.Campaign);
        if (levelData.levelSettings.GridOn != _gridToggle.isOn) { _gridToggle.isOn = !_gridToggle.isOn; }

    }

    public void ToggleButtonOpacity(Toggle toggle)
    {
        toggle.GetComponent<Image>().color = toggle.GetComponent<Image>().color.WithAlpha(toggle.isOn ? 1f : 0.5f);
    }


}
