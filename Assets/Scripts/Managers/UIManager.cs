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
    [SerializeField] private Button _saveButton;
    [SerializeField] private Button _saveAsButton;
    [SerializeField] private Toggle _catalogButton;
    [SerializeField] private GameObject _switchToSandboxButton;

    [SerializeField] private Toggle _gridToggle;

    [SerializeField] private GameObject _catalogMenu;
    [SerializeField] private ClickInputManager _clickInputManager; // This should be moved out of this class eventually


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

    // Called when scene is loaded by LevelBuilder
    public void SetLevelData(LevelMode mode, LevelData levelData)
    {
        _gameModeText.text = mode.ToString();
        _levelCountText.text = levelData.LevelCount.ToString();
        _levelCountText.gameObject.SetActive(levelData.LevelCount > 0);

        _saveButton.interactable = mode == LevelMode.Campaign;
        _saveAsButton.interactable = mode == LevelMode.Sandbox;
        _catalogButton.interactable = mode != LevelMode.Journal;

        _switchToSandboxButton.SetActive(mode == LevelMode.Journal);
        _nextLevelButton.SetActive(mode == LevelMode.Campaign);

        _clickInputManager.enabled = mode != LevelMode.Journal;
        if (levelData.levelSettings.GridOn != _gridToggle.isOn) { _gridToggle.isOn = !_gridToggle.isOn; }

    }

    // Switch from Journal to Sandbox mode
    public void OnClickEditCreation()
    {
        _saveButton.interactable = true;
        _saveAsButton.interactable = true;
        _catalogButton.interactable = true;
        _clickInputManager.enabled = true;

        _gameModeText.text = "Sandbox";
    }

    // Called in Sandbox mode after a new creation is saved
    public void EnableSaveButton()
    {
        _saveButton.interactable = true;
    }

    // Called by Inspector for grid toggle
    public void ToggleButtonOpacity(Toggle toggle)
    {
        toggle.GetComponent<Image>().color = toggle.GetComponent<Image>().color.WithAlpha(toggle.isOn ? 1f : 0.5f);
    }

    public void OnClickCatalogToggle()
    {
        if (_catalogMenu.activeSelf)
        {
            HideCatalog();
        }
        else
        {
            ShowCatalog();
        }
    }
    private void ShowCatalog()
    {
        _catalogMenu.SetActive(true);
    }

    public void HideCatalog()
    {
        _catalogButton.isOn = false;
        _catalogMenu.SetActive(false);
    }

}
