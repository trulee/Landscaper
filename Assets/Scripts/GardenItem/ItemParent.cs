using System.Collections.Generic;
using UnityEngine;

public class ItemParent : MonoBehaviour
{
    [SerializeField] private ItemChild _itemChild;
    [SerializeField] private Footprint _footprint;

    public ItemData _itemData; // leaving this public for now so that copying this object includes this field

    // Called when the item in created 
    public void Init(ItemData _data)
    {
        _itemData = _data;
        _itemChild.SetMesh(_data.mesh);
        if (_data.Materials.Count > 0)
        {
            _itemChild.SetMaterial(_data.Materials[0]);
        }
    }


    // Rotates 90 degrees
    public void Rotate(bool clockwise)
    {
        int rotation = clockwise ? 90 : -90;
        if (_itemData.GetLengthX() == _itemData.GetLengthZ())
        {
            // Just rotate child item
            _itemChild.transform.Rotate(Vector3.up, rotation);
        }
        else
        {
            // transform.position += GetRotatedGridPoint(clockwise);
            transform.Rotate(Vector3.up, rotation);
            // Check and show validity of new position
            SetFootprintMaterial(PlatformManager.Instance.IsPositionAvailable(GetGridPosition(), this));
        }
    }

    // Used for loading saved items and copying an item
    public void SetRotation(float rotation)
    {
        if (_itemData.GetLengthX() == _itemData.GetLengthZ())
        {
            // Use child rotation for square items
            _itemChild.transform.Rotate(Vector3.up, rotation);
        }
        else
        {
            transform.Rotate(Vector3.up, rotation);
        }
    }

    public float GetRotation()
    {
        if (_itemData.GetLengthX() == _itemData.GetLengthZ())
        {
            // Use child rotation for square items
            return _itemChild.transform.rotation.eulerAngles.y;
        }
        else
        {
            return transform.rotation.eulerAngles.y;
        }
    }

    private Vector3 GetRotatedGridPoint(bool clockwise)
    {
        float currentRotation = transform.rotation.eulerAngles.y;
        if (currentRotation == 0)
        {
            return clockwise ? Vector3.forward : Vector3.right;
        }
        else if (currentRotation == 90)
        {
            return clockwise ? Vector3.right : Vector3.back;

        }
        else if (currentRotation == 180)
        {
            return clockwise ? Vector3.back : Vector3.left;

        }
        else if (currentRotation == 270 || currentRotation == -90)
        {
            return clockwise ? Vector3.left : Vector3.forward;
        }
        else
        {
            return Vector3.zero;
        }
    }

    public List<Vector3> GetGridPositionsOccupiedByObject(Vector3 pos)
    {
        // position may be center of square, so floor both coordinates 
        pos = new Vector3(Mathf.Floor(pos.x), 0, Mathf.Floor(pos.z));

        List<Vector3> result = new();
        if (GetItemData().CanOverlap)
        {
            // return empty because this object doesn't take up any space
            return result;
        }

        float currentRotation = transform.rotation.eulerAngles.y;
        int lengthX = GetItemData().GetLengthX();
        int lengthZ = GetItemData().GetLengthZ();

        if (currentRotation == 0)
        {
            // Then pos is bottom left corner of item
            for (int i = 0; i < lengthX; i++)
            {
                if (GetItemData().IsArch && i != 0 && i != lengthX - 1)
                {
                    continue;
                }

                for (int j = 0; j < lengthZ; j++)
                {
                    result.Add(pos + new Vector3(i, 0, j));
                }
            }
        }
        else
        {
            // Then item is LengthX x 1
            for (int i = 0; i < lengthX; i++)
            {
                if (GetItemData().IsArch && i != 0 && i != lengthX - 1)
                {
                    continue;
                }

                if (currentRotation == 90)
                {
                    // Pointing down, -Z
                    result.Add(pos - new Vector3(0, 0, i));
                }
                else if (currentRotation == 180)
                {
                    // Pointing backwards, -X
                    result.Add(pos - new Vector3(i, 0, 0));
                }
                else if (currentRotation == -90 || currentRotation == 270)
                {
                    // Pointing up, +Z
                    result.Add(pos + new Vector3(0, 0, i));
                }
                else
                {
                    Debug.LogError($"Whoops that's not right. {name} has invalid rotation of {currentRotation}");
                }
            }
        }

        return result;
    }

    public void SelectItem()
    {
        SetFootprintVisibility(true);
        _footprint.ShowAsValid();
        PrepareToMoveItem();
    }

    // Returns true on successful placement
    public bool DeselectItem()
    {
        if (PlatformManager.Instance.IsPositionAvailable(GetGridPosition(), this))
        {
            OnSetPlacement();
            return true;
        }
        return false;
    }

    public void OnSetPlacement()
    {
        SetFootprintVisibility(false);
        if (_itemData.IsPath)
        {
            _itemChild.SetPathHeight();
        }
        PlatformManager.Instance.AddItemToGrid(GetGridPosition(), this);
    }

    // Called when an already placed item is getting moved
    public void PrepareToMoveItem()
    {
        PlatformManager.Instance.RemoveItemFromGrid(this);
    }

    private void SetFootprintVisibility(bool isOn)
    {
        _footprint.gameObject.SetActive(isOn);
    }

    #region Getters Setters
    public ItemData GetItemData()
    {
        return _itemData;
    }

    public Vector3 GetGridPosition()
    {
        Vector3 pos = transform.position;
        return new Vector3(Mathf.Floor(pos.x), pos.y, Mathf.Floor(pos.z));
    }

    public void DeleteFromGarden()
    {
        PlatformManager.Instance.RemoveItemFromGrid(this);
        Destroy(gameObject);
    }

    internal void SetFootprintMaterial(bool isValid)
    {
        if (isValid)
        {
            _footprint.ShowAsValid();
        }
        else
        {
            _footprint.ShowAsInvalid();
        }
    }

    #endregion


}
