using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ItemDatabase
{
    private List<ItemData> _allItems;
    private Dictionary<string, ItemData> registryDict;

    public void Initialize()
    {
        _allItems = Resources.LoadAll<ItemData>("TestItems").ToList();

        registryDict = new Dictionary<string, ItemData>();
        foreach (var item in _allItems)
        {
            if (item != null && !registryDict.ContainsKey(item.ItemID))
            {
                registryDict.Add(item.ItemID, item);
            }
            else
            {
                Debug.LogError("Item Database error: Duplicate or null item found in registry. ItemID: " + item?.ItemID);
            }
        }
    }

    public ItemData GetItemFromID(string itemID)
    {
        if (registryDict == null) Initialize(); // Fail-safe

        if (registryDict.TryGetValue(itemID, out var itemData))
        {
            return itemData;
        }

        Debug.LogError($"Item ID '{itemID}' not found in registry!");
        return null;
    }

    public void RegisterItem(ItemData item)
    {
        _allItems.Add(item);
    }
}