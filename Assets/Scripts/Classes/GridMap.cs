
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class GridData
{
    public ItemParent Item;
}

// Tracks and manages which grid spaces are occupied
public class GridMap
{
    // Stores occupied blocks of the grid. The Vector represents the grid cell, not the point in world space.
    // So world space (2.5, 0, 3.5) is equal to grid cell (2, 0, 3). The grid cell is the lower left corner of the square.

    // Fences: Fences use the y value as a false for the orientation. 0 = horizontal, 1 = vertical
    public Dictionary<Vector3, GridData> gridState = new();

    public void AddItemToGrid(Vector3 startPosition, ItemParent itemParent)
    {
        startPosition = FloorVector(startPosition);

        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(startPosition))
        {
            gridState.TryGetValue(p, out GridData d);
            if (d != null)
            {
                // If item is already there, replace it (this is only meant to be used for paths and fences)
                d.Item = itemParent;
            }
            else
            {
                gridState.Add(p, new GridData() { Item = itemParent });
            }
        }
    }

    public void RemoveItemFromGrid(ItemParent itemParent)
    {
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(FloorVector(itemParent.transform.position)))
        {
            if (GetItemAtLocation(p) == itemParent) gridState.Remove(p);
        }
    }

    public bool IsPositionAvailable(Vector3 pos, ItemParent itemParent)
    {
        List<Vector3> takenSpots = itemParent.GetGridPositionsOccupiedByObject(FloorVector(pos));

        return !takenSpots.Any(
            position =>
                !PlatformManager.Instance.IsPointOnTerrain(position) ||
                gridState.ContainsKey(position)
            );
    }

    public bool IsEdgeAvailable(Vector3 pos, bool isHorizontal)
    {
        // Get adjacent cells
        GridData cell1;
        GridData cell2;

        if (isHorizontal)
        {
            gridState.TryGetValue(pos + Vector3.forward, out cell1);
            gridState.TryGetValue(pos + Vector3.back, out cell2);
        }
        else
        {
            gridState.TryGetValue(pos + Vector3.left, out cell1);
            gridState.TryGetValue(pos + Vector3.right, out cell2);
        }

        return cell1 != null && cell2 != null && cell1.Item == cell2.Item;
    }

    public ItemParent GetItemAtLocation(Vector3 pos)
    {

        gridState.TryGetValue(FloorVector(pos), out GridData data);
        return data?.Item;
    }

    public void DeleteAllFromSelection(Vector3 startCell, Vector3 endCell)
    {
        int minX = (int)Mathf.Min(startCell.x, endCell.x);
        int maxX = (int)Mathf.Max(startCell.x, endCell.x);

        int minZ = (int)Mathf.Min(startCell.z, endCell.z);
        int maxZ = (int)Mathf.Max(startCell.z, endCell.z);

        float yValue = startCell.y; // Both start and end should have same y
        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                ItemParent maybeItem = GetItemAtLocation(new(x, yValue, z));
                if (maybeItem != null) maybeItem.DeleteFromGarden();
            }
        }
    }

    public void DeleteFencesFromSelection(Vector3 startPoint, Vector3 endPoint)
    {
        if (startPoint == endPoint)
        {
            return;
        }
        else if (startPoint.magnitude > endPoint.magnitude)
        {
            // Swap them so start point is the smaller, closer to origin one.
            (endPoint, startPoint) = (startPoint, endPoint);
        }

        int DirectionFlag = startPoint.x == endPoint.x ? 1 : 0;

        startPoint.y = DirectionFlag;
        endPoint.y = DirectionFlag;

        // Subtract 1 from the max point bc selection is non-inclusive
        if (startPoint.x != endPoint.x) { endPoint.x--; }
        else if (startPoint.z != endPoint.z) { endPoint.z--; }

        DeleteAllFromSelection(startPoint, endPoint);
    }

    // The objects get places in the center of the grid, but I want the Maps to store whole number integers for readability and flexibility later.
    // Ex. An object at world position (2.5, 0, 3.5) is at grid position (2, 0, 3) 
    private Vector3 FloorVector(Vector3 v)
    {
        return new Vector3(Mathf.Floor(v.x), Mathf.Floor(v.y), Mathf.Floor(v.z));
    }
}


