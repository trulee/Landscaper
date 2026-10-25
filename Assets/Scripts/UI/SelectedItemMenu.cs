using UnityEngine;
using UnityEngine.InputSystem;

public class SelectedItemMenu : MonoBehaviour
{
    public ItemParent _selectedItem;
    private Vector3 _worldPosition = Vector3.zero;
    void Update()
    {
        transform.position = Camera.main.WorldToScreenPoint(_worldPosition);
    }

    public void SetSelectedItem(ItemParent item)
    {
        _selectedItem?.DeselectItem();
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
        ItemParent copy = PlacementManager.Instance.CreateNewObject(_selectedItem.GetItemData());
        SetSelectedItem(copy);
        OnClickMoveObject(); // Go straight to move mode for the new copy
    }

    private void SetPosition(Vector3 targetTransform)
    {
        // Get the 3D world position of an object
        Vector3 worldPos = targetTransform;

        // Convert to pixel coordinates on the screen
        // Vector2 mousePosition = Mouse.current.position.ReadValue();
        // Vector2 offset = new Vector2(100, 100);
        transform.position = Camera.main.WorldToScreenPoint(worldPos);
        _worldPosition = Camera.main.WorldToScreenPoint(worldPos);
    }

}
