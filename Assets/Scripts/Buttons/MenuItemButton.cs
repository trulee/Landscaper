using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class MenuItemButton : MonoBehaviour
{
    [SerializeField] private Image _sprite;
    private ItemData _itemData;

    public void Init(ItemData data)
    {
        _itemData = data;
        if (data.Sprite != null) { _sprite.sprite = data.Sprite; }
    }

    public void OnClick()
    {
        if (_itemData.IsFence)
        {
            PlacementManager.Instance._fencePlacementManager.StartSelectionMode(_itemData);
            PlacementManager.Instance._fencePlacementManager.SetPlacementPending();
        }
        else
        {
            PlacementManager.Instance.StartPlacementMode(_itemData);
        }
    }
}
