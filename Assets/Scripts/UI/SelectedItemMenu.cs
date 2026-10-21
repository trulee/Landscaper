using UnityEngine;
using UnityEngine.InputSystem;

public class SelectedItemMenu : MonoBehaviour
{
    public ItemParent _selectedItem;

    public void SetSelectedItem(ItemParent item)
    {
        _selectedItem?.DeselectItem();
        if (_selectedItem == item)
        {
            Hide();
        }
        else
        {
            SetPosition();
            gameObject.SetActive(true);
            _selectedItem = item;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        _selectedItem = null;
    }

    public void OnClickMoveObject()
    {
        _selectedItem.PrepareToMoveItem();
        PlacementManager.Instance.StartPlacementMode(_selectedItem);
        Hide();
    }

    public void OnClickRotateItem(bool clockwise)
    {
        _selectedItem.Rotate(clockwise);
    }

    public void OnClickDeleteItem()
    {
        _selectedItem.DeleteFromGarden();
        Hide();
    }

    public void OnClickCopyItem()
    {
        ItemParent copy = Instantiate(_selectedItem.GetItemData().ItemPrefab).GetComponent<ItemParent>();
        copy.Init(_selectedItem.GetItemData());
        SetSelectedItem(copy);
        OnClickMoveObject(); // Go straight to move mode for the new copy
    }

    private void SetPosition()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 offset = new Vector2(100, 100);
        transform.position = mousePosition + offset;
    }

}
