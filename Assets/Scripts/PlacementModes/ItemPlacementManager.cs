using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPlacementManager
{
    private ItemData _selectedData;
    private ItemParent _currentPreviewObject;

    public void StartPlacementMode(
            ItemData selectedData)
    {
        _selectedData = selectedData;
        _currentPreviewObject = PlacementManager.Instance.CreateNewObject(_selectedData);
    }

    public void StartMoveItemMode(
        ItemParent item
    )
    {
        _selectedData = item.GetItemData();
        _currentPreviewObject = item;
    }

    // Called when canceling during placement mode
    public void ResetState()
    {
        _selectedData = null;
        if (_currentPreviewObject != null)
        {
            Object.Destroy(_currentPreviewObject.gameObject);
            _currentPreviewObject = null;
        }
    }

    private bool IsPlacementValid(Vector3 position)
    {
        return PlatformManager.Instance.IsPositionAvailable(position, _currentPreviewObject);
    }

    private void UpdatePreviewMaterial(bool isValid)
    {
        _currentPreviewObject.SetFootprintMaterial(isValid);
    }

    public void UpdateImpl()
    {
        // Get mouse coordinates in world
        Vector3? maybeGridPoint = PlatformManager.Instance.GetMouseToTerrainGridCenter();
        if (maybeGridPoint != null)
        {
            Vector3 gridPoint = (Vector3)maybeGridPoint;
            // Move the preview object to the hit point
            bool isValid = false;
            if (_currentPreviewObject != null)
            {
                _currentPreviewObject.transform.position = gridPoint;
                isValid = IsPlacementValid(gridPoint);
                UpdatePreviewMaterial(isValid);
            }

            // Rotate object with <> brackets keys
            // if (Keyboard.current.periodKey.wasPressedThisFrame)
            // {
            //     if (_currentPreviewObject != null)
            //     {
            //         _currentPreviewObject.transform.Rotate(Vector3.up, -_rotation_speed);
            //     }
            // }
            // if (Keyboard.current.commaKey.wasPressedThisFrame)
            // {
            //     if (_currentPreviewObject != null)
            //     {
            //         _currentPreviewObject.transform.Rotate(Vector3.up, _rotation_speed);
            //     }
            // }


            // If the player clicks, finalize placement (only if valid)
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (isValid)
                {
                    if (Keyboard.current.shiftKey.isPressed)
                    {
                        PlacementPostProcessing(_currentPreviewObject);
                        float rotation = _currentPreviewObject.GetComponent<ItemParent>().GetRotation();
                        // Create another item when shift is being held
                        _currentPreviewObject = PlacementManager.Instance.CreateNewObject(_selectedData);
                        // Set to match rotation
                        _currentPreviewObject.SetRotation(rotation);
                    }
                    else
                    {
                        PlacementPostProcessing(_currentPreviewObject);
                        FinishPlacement();
                    }
                }
            }
        }

    }

    private void PlacementPostProcessing(ItemParent placedObject)
    {
        placedObject.OnSetPlacement();
    }

    // Finish placement mode, not cancel, and don't continue placement mode
    private void FinishPlacement()
    {
        _selectedData = null;
        _currentPreviewObject = null;
        PlacementManager.Instance.CancelPlacementMode();
    }
}