using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class LevelBuilder : MonoBehaviour
{
    public LevelData _levelData;
    [SerializeField] private GameObject _itemContainer;
    [SerializeField] private LightController _lightController;
    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    public ItemDatabase _itemDatabase; // Should this be stored here?

    void Start()
    {
        LevelTransitionManager m = LevelTransitionManager.Instance;
        if (m == null)
        {
            // Only for testing - loading the GameScene directly will hit this
            _levelData = (LevelData)ScriptableObject.CreateInstance("LevelData");
            _levelData.InitSandboxLevelData();
        }
        else
        {
            _levelData = m.LevelData;
        }

        _itemDatabase = new();
        _itemDatabase.Initialize();

        // Set up the scene
        LoadSavedItems(); // load the items first!
        UIManager.Instance.SetLevelData(m?.LevelMode ?? LevelMode.Sandbox, _levelData); // UI set up
        PlatformManager.Instance.SetUpLevel(_levelData);
        _lightController.SetStateByIndex(_levelData.levelSettings.LightStyleIndex);

    }

    public void OnClickNextLevel()
    {
        OnClickSaveAs(); // Save diorama to Saved Creations 
        LevelTransitionManager.Instance.OnClickNextLevel();
    }

    public void OnClickSave()
    {
        SaveCurrentLevelState();
    }

    public void OnClickSaveAs()
    {
        _levelData = _levelData.GenDeepCopy();
        SaveCurrentLevelState();
        if (_levelData.CustomName == "")
        {
            _levelData.CustomName = $"My Level {_levelData.LevelCount}";
        }
        LevelTransitionManager.Instance.AddSavedCreation(_levelData);
        UIManager.Instance.EnableSaveButton();
    }

    // Update the current LevelData object
    private void SaveCurrentLevelState()
    {
        UIManager.Instance.ForceCloseItemContextMenu();

        _levelData.Items = GetAllItems(PlacementManager.Instance.GetItemContainer());
        _levelData.Paths = GetAllItems(PlacementManager.Instance.GetPathContainer());
        _levelData.Walls = GetAllItems(PlacementManager.Instance.GetFenceContainer());

        _levelData.levelSettings.GridOn = PlatformManager.Instance.IsGridOn();
        _levelData.levelSettings.LightStyleIndex = _lightController.CurrentStateIndex;
    }

    private void LoadSavedItems()
    {
        // removed .Concat(_levelData.Walls)
        foreach (ItemSaveData saveData in _levelData.Items.Concat(_levelData.Paths))
        {
            ItemData itemData = _itemDatabase.GetItemFromID(saveData.ItemID);
            Vector3 pos = new(saveData.PositionX, saveData.PositionY, saveData.PositionZ);
            ItemParent parent = PlacementManager.Instance.CreateNewObject(itemData);

            parent.gameObject.transform.SetPositionAndRotation(pos, Quaternion.identity);
            parent.SetRotation(saveData.RotationY);

            parent.OnSetPlacement();
        }
    }

    private List<ItemSaveData> GetAllItems(GameObject container)
    {
        // TODO later handle nested items
        List<ItemSaveData> saveData = new();
        List<ItemParent> items = container.GetComponentsInChildren<ItemParent>().ToList();
        foreach (ItemParent i in items)
        {
            saveData.Add(new ItemSaveData(i));
        }

        return saveData;
    }

    public void SaveCreationTitle(string arg)
    {
        _levelData.CustomName = arg;
    }


}