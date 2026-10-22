using UnityEngine;

// For prototyping
public class ItemSpawner : MonoBehaviour
{
    public ItemData _itemPrefab;

    public void SpawnItem()
    {
        PlacementManager.Instance.StartPlacementMode(_itemPrefab, false);
    }
}
