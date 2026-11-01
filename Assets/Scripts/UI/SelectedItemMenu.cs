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
        ItemParent prev = _selectedItem;
        if (DeselectCurrentItem())
        {
            if (prev == item)
            {
                Hide();
            }
            else
            {
                _worldPosition = item.gameObject.transform.position;
                _selectedItem = item;
                _selectedItem.SelectItem();
                gameObject.SetActive(true);
            }
        }
    }

    // Note that Hide does not deselect the item
    public void Hide()
    {
        gameObject.SetActive(false);
        _selectedItem = null;
    }

    // Note that deselect does not hide the item menu
    public bool DeselectCurrentItem()
    {
        bool result = _selectedItem == null || _selectedItem.DeselectItem();
        if (result)
        {
            _selectedItem = null;
        }
        return result;
    }

    public void OnClickMoveObject()
    {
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
        ItemParent og = _selectedItem;
        if (DeselectCurrentItem())
        {
            ItemParent copy = PlacementManager.Instance.CreateNewObject(og.GetItemData());
            copy.SetRotation(og.GetRotation());
            SetSelectedItem(copy);
            OnClickMoveObject(); // Go straight to move mode for the new copy
        }
    }

}
