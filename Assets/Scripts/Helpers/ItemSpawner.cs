using UnityEngine;

// For prototyping
public class ItemSpawner : MonoBehaviour
{
    public ItemData _itemPrefab;

    public void SpawnItem()
    {
        Debug.Log("ItemSpawner used");
        PlacementManager.Instance.StartPlacementMode(_itemPrefab);
    }
}
