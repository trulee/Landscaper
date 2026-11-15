using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Placement Manager will deal with placing the first tile, then on click this manager will take over
public class PathPlacementManager
{
    private GameObject _deletionHighlightObject;
    private ItemData _currentItemData;

    // public Grid _grid;

    public bool IsPlacementPending = false;
    public bool IsDeletionPending = false;
    public bool IsPlacementActive = false;
    public bool IsDeletionActive = false;

    private GameObject _previewStarter;
    private List<GameObject> _previewObjects = new();

    // cell space (whole numbers)
    public Vector3 _startCell;
    public Vector3 _endCell;

    public PathPlacementManager(GameObject cellHighlight)
    {
        _deletionHighlightObject = cellHighlight;
    }

    // Mode for placing the first tile
    public void StartSelectionMode(ItemData itemData)
    {
        _currentItemData = itemData;

        IsPlacementActive = false;
        IsDeletionActive = false;
        _previewObjects.Clear();

        if (itemData != null)
        {
            IsPlacementPending = true;
            IsDeletionPending = false;

            _previewStarter = PlacementManager.Instance.CreateNewObject(itemData).gameObject;
        }
        else
        {
            _deletionHighlightObject.SetActive(true);
            _previewStarter = _deletionHighlightObject;
            IsDeletionPending = true;
            IsPlacementPending = false;
        }
    }

    private void StartPlacementMode()
    {
        IsPlacementActive = true;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;

        _previewObjects.Add(_previewStarter);
        // _startCell = new Vector3(Mathf.Floor(startCell.x), Mathf.Floor(startCell.z));
        _endCell = _startCell;
    }

    private void StartDeletionMode()
    {
        IsPlacementActive = false;
        IsDeletionActive = true;

        IsPlacementPending = false;
        IsDeletionPending = false;

        // _startCell = new Vector3(Mathf.Floor(startCell.x), Mathf.Floor(startCell.z));
        _endCell = _startCell;
    }

    // Called when canceling during placement mode
    public void ResetState()
    {
        IsPlacementActive = false;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;
        _deletionHighlightObject.SetActive(false);

        // Delete preview objects
        foreach (var path in _previewObjects)
        {
            Object.Destroy(path);
        }
        _previewObjects.Clear();
        if (_previewStarter != null && _previewStarter != _deletionHighlightObject)
        {

            Object.Destroy(_previewStarter);
            _previewStarter = null;
        }
    }

    public void CreatePreviewItem()
    {
        _previewObjects.Add(PlacementManager.Instance.CreateNewObject(_currentItemData).gameObject);
    }

    public void UpdateImpl()
    {
        if (IsPlacementPending || IsDeletionPending)
        {
            // Setting starting cell
            // Get mouse coordinates in world
            Vector3? maybeGridPoint = PlatformManager.Instance.GetMouseToTerrainGridCenter();
            if (maybeGridPoint != null)
            {
                _previewStarter.transform.position = maybeGridPoint.Value;
                _startCell = new Vector3(Mathf.Floor(maybeGridPoint.Value.x), 0, Mathf.Floor(maybeGridPoint.Value.z));
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                // On click, go to placement or deletion mode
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
            // Click and drag to set ending cell
            // Get mouse coordinates in world 
            Vector3? maybeGridPoint = PlatformManager.Instance.GetMouseToTerrainGridCell();

            if (maybeGridPoint != null)
            {
                if (_endCell != maybeGridPoint.Value)
                {
                    _endCell = maybeGridPoint.Value;
                    if (IsPlacementActive)
                    {
                        UpdateSelectionPreview();
                    }
                    else if (IsDeletionActive)
                    {
                        UpdateDeletionPreview();
                    }
                }
            }
        }
        else if (IsPlacementActive && !Mouse.current.leftButton.isPressed)
        {
            // Release click to finish selection or deletion
            IsPlacementActive = false;
            FinishSelection();
        }
        else if (IsDeletionActive && !Mouse.current.leftButton.isPressed)
        {
            IsDeletionActive = false;
            FinishDeletion();
        }
    }
    private void UpdatePreviewPoolCount(int total)
    {
        while (_previewObjects.Count < total)
        {
            CreatePreviewItem();
        }
    }
    private void UpdateSelectionPreview()
    {
        int minX = (int)Mathf.Min(_startCell.x, _endCell.x);
        int maxX = (int)Mathf.Max(_startCell.x, _endCell.x);

        int minZ = (int)Mathf.Min(_startCell.z, _endCell.z);
        int maxZ = (int)Mathf.Max(_startCell.z, _endCell.z);

        int index = 0;

        UpdatePreviewPoolCount((maxX - minX + 1) * (maxZ - minZ + 1));

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                _previewObjects[index].SetActive(true);

                _previewObjects[index].transform.position =
                    CellCenterWorldPosition(x, z);

                index++;
            }
        }

        // Deactivate any leftover preview tiles.
        for (int i = index; i < _previewObjects.Count; i++)
        {
            _previewObjects[i].SetActive(false);
        }
    }

    private void UpdateDeletionPreview()
    {
        int minX = (int)Mathf.Min(_startCell.x, _endCell.x);
        int maxX = (int)Mathf.Max(_startCell.x, _endCell.x);

        int minZ = (int)Mathf.Min(_startCell.z, _endCell.z);
        int maxZ = (int)Mathf.Max(_startCell.z, _endCell.z);

        // Get center of selection area
        Vector3 center = new(
            ((_startCell.x + _endCell.x) / 2f) + 0.5f,
            0.001f,
            ((_startCell.z + _endCell.z) / 2f) + 0.5f
            );

        // Move deletion highlight to center
        _previewStarter.transform.position = center;

        // Scale deletion highlight to cover entire area
        Vector3 scale = new Vector3(
            Mathf.Abs(maxX - minX) + 1,
            1,
            Mathf.Abs(maxZ - minZ) + 1
            );
        _previewStarter.transform.localScale = scale;
    }

    private void FinishSelection()
    {
        // Place tiles
        foreach (var tile in _previewObjects)
        {
            if (tile.activeSelf)
            {
                PlacementPostProcessing(tile);
            }
            else
            {
                Object.Destroy(tile);
            }
        }

        // Reset state and continue placement mode
        _previewObjects.Clear();
        PlacementManager.Instance.StartPlacementMode(_currentItemData);
    }

    private void FinishDeletion()
    {
        PlatformManager.Instance.RemoveFromItemsPathArea(_startCell, _endCell);
        _deletionHighlightObject.transform.localScale = Vector3.one;

        // Reset state and continue placement mode
        StartSelectionMode(null);
    }

    private Vector3 CellCenterWorldPosition(int x, int z)
    {
        return new Vector3(x + 0.5f, 0, z + 0.5f);
    }

    private void PlacementPostProcessing(GameObject placedObject)
    {
        ItemParent placedItemParent = placedObject.GetComponent<ItemParent>();
        placedItemParent.OnSetPlacement();
    }

}