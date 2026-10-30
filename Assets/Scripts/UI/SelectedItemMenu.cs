using UnityEngine;
using UnityEngine.InputSystem;

public class SelectedItemMenu : MonoBehaviour
{
    public ItemParent _selectedItem;
    private Vector3 _worldPosition;

    void Update()
    {
        transform.position = Camera.main.WorldToScreenPoint(_worldPosition);
    }

    public void SetSelectedItem(ItemParent item)
    {
        DeselectItem();
        if (_selectedItem == item)
        {
            Hide();
        }
        else
        {
            _worldPosition = item.gameObject.transform.position;
            _selectedItem = item;
            gameObject.SetActive(true);
        }
    }

    // Note that Hide does not deselect the item
    public void Hide()
    {
        gameObject.SetActive(false);
        _selectedItem = null;
    }

    // Note that deselect does not hide the item menu
    public void DeselectItem()
    {
        _selectedItem?.DeselectItem();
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
        ItemParent copy = PlacementManager.Instance.CreateNewObject(_selectedItem.GetItemData());
        copy.SetRotation(_selectedItem.GetRotation());
        SetSelectedItem(copy);
        OnClickMoveObject(); // Go straight to move mode for the new copy
    }

}
