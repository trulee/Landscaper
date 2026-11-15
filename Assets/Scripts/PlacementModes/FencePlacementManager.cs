using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FencePlacementManager
{
    private GameObject _vertexSelectHighlight;
    // cell vertices (whole numbers)
    public Vector3 _startPoint;
    public Vector3 _endPoint;
    public bool IsPlacementPending = false;
    public bool IsDeletionPending = false;
    public bool IsPlacementActive = false; // Placing fences from startPoint to EndPoint
    public bool IsDeletionActive = false; // Deleting fences from startPoint to End Point
    public ItemData _currentItemData;

    private List<ItemParent> _previewObjects = new();

    private Quaternion HorizontalAngle = Quaternion.identity;
    private Quaternion VerticalAngle = Quaternion.Euler(new Vector3(0, -90, 0));

    public FencePlacementManager(GameObject vertexSelectHighlight)
    {
        _vertexSelectHighlight = vertexSelectHighlight;
    }

    public void StartSelectionMode(ItemData itemData)
    {
        _currentItemData = itemData;

        IsPlacementActive = false;
        IsDeletionActive = false;
        _previewObjects.Clear();

        _vertexSelectHighlight.SetActive(true);

        if (itemData == null)
        {
            SetDeletionPending();
        }
        else
        {
            SetPlacementPending();
        }
    }

    public void StartPlacementMode()
    {
        IsPlacementActive = true;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;

        _endPoint = _startPoint;
    }

    public void StartDeletionMode()
    {
        IsPlacementActive = false;
        IsDeletionActive = true;

        IsPlacementPending = false;
        IsDeletionPending = false;

        _endPoint = _startPoint;

    }

    public void SetPlacementPending()
    {
        IsPlacementPending = true;
    }

    public void SetDeletionPending()
    {
        IsDeletionPending = true;
    }

    public void ResetState()
    {
        IsPlacementActive = false;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;

        _vertexSelectHighlight.SetActive(false);
    }

    public void UpdateImpl()
    {
        if (IsPlacementPending || IsDeletionPending)
        {
            Vector3? point = MouseToGridPoint();
            if (point != null)
            {
                _vertexSelectHighlight.transform.position = point.Value;
                _startPoint = point.Value;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject())
            {
                if (IsPlacementPending)
                {
                    StartPlacementMode();
                }
                else if (IsDeletionPending)
                {
                    StartDeletionMode();
                }
                else
                {
                    Debug.LogError("Umm something went wrong");
                    PlacementManager.Instance.CancelPlacementMode();
                }
            }
        }
        else if ((IsPlacementActive || IsDeletionActive) && Mouse.current.leftButton.isPressed)
        {
            Vector3? point = GetEndPoint();
            if (point != null)
            {
                _vertexSelectHighlight.transform.position = point.Value;
                _endPoint = point.Value;
                if (IsPlacementActive)
                {
                    UpdateSelectionPreview();
                }
                else
                {
                    UpdateDeletionPreview();
                }
            }
        }
        else if ((IsPlacementActive || IsDeletionActive) && !Mouse.current.leftButton.isPressed)
        {
            if (IsPlacementActive)
            {
                FinishSelection();
            }
            else
            {
                FinishDeletion();
            }
        }
    }

    private void UpdateSelectionPreview()
    {
        int minX = (int)Mathf.Min(_startPoint.x, _endPoint.x);
        int maxX = (int)Mathf.Max(_startPoint.x, _endPoint.x);

        int minZ = (int)Mathf.Min(_startPoint.z, _endPoint.z);
        int maxZ = (int)Mathf.Max(_startPoint.z, _endPoint.z);

        int index = 0;

        // Since fences are always in a straight line, either the X or Z difference will be 0
        UpdateFencePreviewCount(Mathf.Max(maxX - minX, maxZ - minZ));
        if (_previewObjects.Count == 0)
        {
            return;
        }

        // Subtract 1 from the end point bc we won't place a fence there
        if (minX != maxX) { maxX--; }
        else if (minZ != maxZ) { maxZ--; }

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                _previewObjects[index].gameObject.SetActive(true);

                _previewObjects[index].transform.position = new Vector3(x, 0, z);
                _previewObjects[index].transform.localRotation = _startPoint.x == _endPoint.x ? VerticalAngle : HorizontalAngle;

                index++;
            }
        }

        // Deactivate any leftover preview tiles.
        for (int i = index; i < _previewObjects.Count; i++)
        {
            _previewObjects[i].gameObject.SetActive(false);
        }
    }

    private void UpdateDeletionPreview()
    {
        // todo idk
    }

    private void FinishSelection()
    {
        foreach (ItemParent fence in _previewObjects)
        {
            // Todo save fence to grid here
            if (fence.gameObject.activeSelf)
            {
                PlatformManager.Instance.AddItemToGrid(fence.transform.position, fence);
            }
            else
            {
                Object.Destroy(fence.gameObject);
            }
        }

        // Reset state
        SetPlacementPending();
        StartSelectionMode(_currentItemData);
    }

    private void FinishDeletion()
    {
        Debug.Log("Deletion!");
        PlatformManager.Instance.RemoveFence(_startPoint, _endPoint);
        StartSelectionMode(null);
    }


    // Get mouse position to nearest grid vertex
    private Vector3? MouseToGridPoint()
    {
        Vector3? hitPoint = PlatformManager.Instance.GetMouseToTerrain();
        if (hitPoint != null)
        {
            return new Vector3(Mathf.RoundToInt(hitPoint.Value.x), 0, Mathf.RoundToInt(hitPoint.Value.z));
        }
        else
        {
            return null;
        }
    }

    private Vector3? GetEndPoint()
    {
        Vector3? hitPoint = PlatformManager.Instance.GetMouseToTerrain();
        if (hitPoint != null)
        {
            int mouseX = Mathf.RoundToInt(hitPoint.Value.x);
            int mouseZ = Mathf.RoundToInt(hitPoint.Value.z);
            if (Mathf.Abs(mouseX - _startPoint.x) > Mathf.Abs(mouseZ - _startPoint.z))
            {
                return new(mouseX, 0, _startPoint.z);
            }
            else
            {
                return new(_startPoint.x, 0, mouseZ);
            }
        }
        else
        {
            return null;
        }
    }

    // TODO consolidate with PlacementManager
    private void CreatePreviewItem()
    {
        GameObject obj = Object.Instantiate(_currentItemData.ItemPrefab, Vector3.down * 50, Quaternion.identity, PlacementManager.Instance.GetFenceContainer().transform);
        ItemParent itemParent = obj.GetComponent<ItemParent>();
        itemParent.Init(_currentItemData);
        _previewObjects.Add(itemParent);
    }

    private void UpdateFencePreviewCount(int total)
    {
        while (_previewObjects.Count < total)
        {
            CreatePreviewItem();
        }
    }
}