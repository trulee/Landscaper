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
    [SerializeField] private Toggle VisibleGridToggle;
    public ItemDatabase _itemDatabase;

    void Start()
    {
        LevelTransitionManager m = LevelTransitionManager.Instance;
        if (m == null)
        {
            _levelData = (LevelData)ScriptableObject.CreateInstance("LevelData");
            _levelData.InitSandboxLevelData();
            UIManager.Instance.SetLevelData(LevelMode.Sandbox, _levelData);

            return;
        }
        _levelData = m.LevelData;

        _itemDatabase = new();
        _itemDatabase.Initialize();

        Debug.Log("Loading items");
        LoadSavedItems(); // load the items
        // TODO generate the item map, set up atmosphere settings, generate the level goals ui, 

        UIManager.Instance.SetLevelData(m.LevelMode, _levelData); // UI set up

    }

    public void OnClickNextLevel()
    {
        SaveLevelData();
        LevelTransitionManager.Instance.OnClickNextLevel();
    }

    public void SaveLevelData()
    {
        LevelData data = _levelData.GenDeepCopy();
        data.Items = GetAllItems();

        data.levelSettings.GridOn = VisibleGridToggle.isOn;

        LevelTransitionManager.Instance.AddSavedCreation(data);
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