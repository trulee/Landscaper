using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder;

// Manager for the terrain platform itself. Handles storing locations for each item/path
public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance { get; private set; }
    [SerializeField] private LayerMask layerMask; // Surface. Use to find the point on the terrain that the mouse is pointing to.
    [SerializeField] private GameObject _visibleGrid;
    [SerializeField] private GameObject _terrainPlane; // Plane has pivot in center instead of corner, so i have to move it separately
    [SerializeField] private Grid _grid;

    [SerializeField] private GameObject _cameraFocus;
    [SerializeField] private GameObject _platform;
    [SerializeField] private PathPlacementManager _pathPlacementManager;

    private LevelData _levelData;

    // A map for each type of object. Water gets placed in both ItemMap and PathMap
    public GridMap ItemMap = new();
    public GridMap PathMap = new();
    public GridMap FenceMap = new();

    void Awake()
    {
        // Singleton 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetUpLevel(LevelData levelData)
    {
        _levelData = levelData;
        SetGridVisibility(levelData.levelSettings.GridOn);
        Vector3 center = new(levelData.LengthX / 2f, 0, levelData.LengthZ / 2f);

        _cameraFocus.transform.position = center + new Vector3(0, 0.3f, 0);
        _terrainPlane.transform.position = center + new Vector3(0, 0.01f, 0);

        _platform.transform.localScale = new(levelData.LengthX / 10f, 1, levelData.LengthZ / 10f); // default scale is 10x10 grid
        _terrainPlane.transform.localScale = new(levelData.LengthX / 10f, 1, levelData.LengthZ / 10f);
    }

    public void CustomPrintGrid()
    {
        foreach (Vector3 pos in ItemMap.gridState.Keys)
        {
            Debug.Log(pos);
        }
    }

    public void SetGridVisibility(bool isVisible)
    {
        _visibleGrid.SetActive(isVisible);
    }

    public bool IsGridOn()
    {
        return _visibleGrid.activeSelf;
    }

    public bool IsPositionAvailable(Vector3 pos, ItemParent itemParent)
    {
        if (itemParent.GetItemData().IsFloor())
        {
            return true;
        }
        else if (itemParent.GetItemData().IsWall())
        {
            // Check if an item is blocking the edge that the fence is on
            return ItemMap.IsEdgeAvailable(pos, itemParent.transform.rotation == Quaternion.identity);
        }
        else if (itemParent.GetItemData().IsItem())
        {
            // TODO check fence map
            return ItemMap.IsPositionAvailable(pos, itemParent);
        }

        return true;
    }

    public void AddItemToGrid(Vector3 pos, ItemParent itemParent)
    {
        if (itemParent.GetItemData().IsFloor())
        {
            ItemParent maybePath = PathMap.GetItemAtLocation(pos);
            if (maybePath != null)
            {
                maybePath.DeleteFromGarden();
            }

            PathMap.AddItemToGrid(pos, itemParent);
        }

        // If placing water, remove any objects blocking it
        if (itemParent.GetItemData().IsWater())
        {
            ItemParent maybeItem = ItemMap.GetItemAtLocation(pos);
            if (maybeItem != null)
            {
                maybeItem.DeleteFromGarden();
            }
        }

        if (!itemParent.GetItemData().IsWall() && (!itemParent.GetItemData().IsFloor() || itemParent.GetItemData().IsWater()))
        {
            ItemMap.AddItemToGrid(pos, itemParent);
        }

        if (itemParent.GetItemData().IsWall())
        {
            ItemParent maybeWall = FenceMap.GetItemAtLocation(itemParent.GetGridPositionsOccupiedByObject(pos).First());
            if (maybeWall != null)
            {
                maybeWall.DeleteFromGarden();
            }
            FenceMap.AddItemToGrid(pos, itemParent);
        }
    }

    // Does not delete GameObject, just removes it from the grid
    public void RemoveItemFromGrid(ItemParent itemParent)
    {
        if (itemParent.GetItemData().IsFloor())
        {
            PathMap.RemoveItemFromGrid(itemParent);
        }
        if (itemParent.GetItemData().IsItem() || itemParent.GetItemData().IsWater())
        {
            ItemMap.RemoveItemFromGrid(itemParent);
        }
        if (itemParent.GetItemData().IsWall())
        {
            FenceMap.RemoveItemFromGrid(itemParent);
        }
    }

    public void RemoveFromItemsPathArea(Vector3 startCell, Vector3 endCell)
    {
        PathMap.DeleteAllFromSelection(startCell, endCell);
    }

    public void RemoveFence(Vector3 startPoint, Vector3 endPoint)
    {
        FenceMap.DeleteFencesFromSelection(startPoint, endPoint);
    }


    // Returns the space on the grid that the mouse is over, bottom center of the grid cell (0.5, 0, 0.5). Null if mouse is not over terrain.
    // Used for placing items and paths
    public Vector3? GetMouseToTerrainGridCenter()
    {
        Vector3? hitPoint = GetMouseToTerrain();
        if (hitPoint != null)
        {
            Vector3 gridPoint = _grid.GetCellCenterWorld(_grid.WorldToCell(hitPoint.Value));
            // Clamp to terrain
            if (!IsPointOnTerrain(gridPoint))
            {
                gridPoint.x = Mathf.Clamp(gridPoint.x, 0, _levelData.LengthX - (_grid.cellSize.x / 2f));
                gridPoint.z = Mathf.Clamp(gridPoint.z, 0, _levelData.LengthZ - (_grid.cellSize.z / 2f));
            }
            gridPoint.Scale(new Vector3(1, 0, 1));

            return gridPoint;
        }
        else
        {
            return null;
        }
    }

    // Bottom left cell is (0,0,0)
    public Vector3? GetMouseToTerrainGridCell()
    {
        Vector3? v = GetMouseToTerrainGridCenter();
        if (v == null)
        {
            return null;
        }
        else
        {
            return GetTerrainCell(v.Value);
        }
    }

    private Vector3 GetTerrainCell(Vector3 v)
    {
        return new Vector3(Mathf.Floor(v.x), 0, Mathf.Floor(v.z));
    }

    public Vector3? GetMouseToTerrain()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            return hit.point;
        }
        else
        {
            return null;
        }
    }

    public bool IsPointOnTerrain(Vector3 position)
    {
        return position.x < _levelData.LengthX &&
               position.z < _levelData.LengthZ &&
               position.x >= 0 &&
               position.z >= 0;
    }

}

