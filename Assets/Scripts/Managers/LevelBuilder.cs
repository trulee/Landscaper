using UnityEngine;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine.UI;

[Serializable]
public class LevelBuilder : MonoBehaviour
{
    public LevelData _levelData;
    [SerializeField] private GameObject _itemContainer;
    [SerializeField] private LightController _lightController;
    public ItemDatabase _itemDatabase;

    void Start()
    {
        LevelTransitionManager m = LevelTransitionManager.Instance;
        if (m == null)
        {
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
        SaveLevelData();
        LevelTransitionManager.Instance.OnClickNextLevel();
    }

    public void SaveLevelData()
    {
        LevelData copyData = _levelData.GenDeepCopy();
        copyData.Items = GetAllItems();

        copyData.levelSettings.GridOn = PlatformManager.Instance.IsGridOn();
        copyData.levelSettings.LightStyleIndex = _lightController.CurrentStateIndex;
        LevelTransitionManager.Instance.AddSavedCreation(copyData);
    }

    private void LoadSavedItems()
    {
        foreach (ItemSaveData saveData in _levelData.Items)
        {
            ItemData itemData = _itemDatabase.GetItemFromID(saveData.ItemID);
            Vector3 pos = new(saveData.PositionX, saveData.PositionY, saveData.PositionZ);
            ItemParent parent = PlacementManager.Instance.CreateNewObject(itemData);

            parent.gameObject.transform.SetPositionAndRotation(pos, Quaternion.identity);
            parent.SetRotation(saveData.RotationY);

            parent.OnSetPlacement();
        }
    }

    private List<ItemSaveData> GetAllItems()
    {
        // TODO later handle nested items
        List<ItemSaveData> saveData = new();
        // PlacementManager.Instance.GetItemContainer()
        List<ItemParent> items = _itemContainer.GetComponentsInChildren<ItemParent>().ToList();
        foreach (ItemParent i in items)
        {
            saveData.Add(new ItemSaveData(i));
        }

        return saveData;
    }


}