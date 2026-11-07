using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Placement Manager will deal with placing the first tile, then on click this manager will take over
public class PathPlacementManager : MonoBehaviour
{
    [SerializeField] private GameObject _pathContainer;
    [SerializeField] private LayerMask layerMask; // Terrain. Use to find the point on the terrain that the mouse is pointing to.
    [SerializeField] private GameObject _deletionHighlightObject;
    private ItemData _selectedData;

    public Grid _grid;

    public bool IsPlacementActive = false;
    public bool IsDeletionActive = false;


    private List<GameObject> _previewObjects = new();
    public Vector2 _startCell;
    public Vector2 _endCell;

    public void StartPlacementMode(
           GameObject startPathTile, ItemData itemData, Vector3 startCell)
    {
        _selectedData = itemData;
        _previewObjects.Add(startPathTile);
        _startCell = new Vector3(Mathf.Floor(startCell.x), Mathf.Floor(startCell.z));
        _endCell = _startCell;

        // CreatePreviewItem();
        IsPlacementActive = true;
        // UIManager.Instance.HideCatalog();
    }

    public void StartDeletionMode(Vector3 startCell)
    {
        IsPlacementActive = false;
        IsDeletionActive = true;
        _startCell = new Vector3(Mathf.Floor(startCell.x), Mathf.Floor(startCell.z));
        _endCell = _startCell;
    }

    public void CancelPlacementMode()
    {
        foreach (var path in _previewObjects)
        {
            Destroy(path);
        }

        StartCoroutine(EndPlacementMode());
    }

    private System.Collections.IEnumerator EndPlacementMode()
    {
        yield return null; // Waits exactly 1 frame
        IsPlacementActive = false;
    }

    public void CreatePreviewItem()
    {
        GameObject obj = Instantiate(_selectedData.ItemPrefab, Vector3.down * 50, Quaternion.identity, _pathContainer.transform);
        ItemParent itemParent = obj.GetComponent<ItemParent>();
        itemParent.Init(_selectedData);
        _previewObjects.Add(obj);
    }

    void Update()
    {
        if ((IsPlacementActive || IsDeletionActive) && Mouse.current.leftButton.isPressed)
        {
            // Get mouse coordinates in world 
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            Vector3 offsetFromCenter = new(_grid.cellSize.x / 2f, _grid.cellSize.y / 2f, _grid.cellSize.z / 2f);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                Vector3 gridPoint = _grid.GetCellCenterWorld(_grid.WorldToCell(hit.point)) - offsetFromCenter;
                Vector2 newEndCell = new Vector2(gridPoint.x, gridPoint.z);
                if (_endCell != newEndCell)
                {
                    _endCell = newEndCell;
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
            Debug.Log("Mouse up");
            IsPlacementActive = false;

            FinishSelection();
        }
        else if (IsDeletionActive && !Mouse.current.leftButton.isPressed)
        {
            Debug.Log("Mouse up");
            IsDeletionActive = false;
            FinishDeletion();
        }
    }
    private void UpdateTilePreviewCount(int total)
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

        int minZ = (int)Mathf.Min(_startCell.y, _endCell.y);
        int maxZ = (int)Mathf.Max(_startCell.y, _endCell.y);

        int index = 0;

        UpdateTilePreviewCount((maxX - minX + 1) * (maxZ - minZ + 1));

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                _previewObjects[index].SetActive(true);

                _previewObjects[index].transform.position =
                    GridToWorldPosition(x, z);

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

        int minZ = (int)Mathf.Min(_startCell.y, _endCell.y);
        int maxZ = (int)Mathf.Max(_startCell.y, _endCell.y);

        // Get center of selection area
        Vector3 center = new(
            ((_startCell.x + _endCell.x) / 2f) + 0.5f,
            0.001f,
            ((_startCell.y + _endCell.y) / 2f) + 0.5f
            );

        // Move deletion highlight to center
        _deletionHighlightObject.transform.position = center;

        // Scale deletion highlight to cover entire area
        Vector3 scale = new Vector3(
            Mathf.Abs(maxX - minX) + 1,
            1,
            Mathf.Abs(maxZ - minZ) + 1
            );
        _deletionHighlightObject.transform.localScale = scale;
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
                Destroy(tile);
            }
        }
        // Reset state
        _previewObjects.Clear();
        PlacementManager.Instance.StartPlacementMode(_selectedData);
        _selectedData = null;
    }

    private void FinishDeletion()
    {
        PlatformManager.Instance.RemoveFromItemsPathArea(_startCell, _endCell);
        _deletionHighlightObject.SetActive(false);
        _deletionHighlightObject.transform.localScale = Vector3.one;
    }

    private Vector3 GridToWorldPosition(int x, int z)
    {
        return new Vector3(x + 0.5f, 0, z + 0.5f);
    }

    private void PlacementPostProcessing(GameObject placedObject)
    {
        ItemParent placedItemParent = placedObject.GetComponent<ItemParent>();
        placedItemParent.OnSetPlacement();
    }

}