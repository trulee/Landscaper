
using System;
using System.Collections.Generic;
using System.Linq;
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
    public Dictionary<Vector3, GridData> gridState = new();

    public void AddItemToGrid(Vector3 startPosition, ItemParent itemParent)
    {
        startPosition = FloorVector(startPosition);
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(startPosition))
        {
            gridState.TryGetValue(p, out GridData d);
            if (d != null)
            {
                // If item is already there, replace it (this is only meant to be used for paths)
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

    public ItemParent GetItemAtLocation(Vector3 pos)
    {
        gridState.TryGetValue(FloorVector(pos), out GridData data);
        return data?.Item;
    }

    public void DeleteAllFromSelection(Vector2 startCell, Vector2 endCell)
    {
        int minX = (int)Mathf.Min(startCell.x, endCell.x);
        int maxX = (int)Mathf.Max(startCell.x, endCell.x);

        int minZ = (int)Mathf.Min(startCell.y, endCell.y);
        int maxZ = (int)Mathf.Max(startCell.y, endCell.y);

        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                ItemParent maybeItem = GetItemAtLocation(new(x, 0, z));
                if (maybeItem != null) maybeItem.DeleteFromGarden();
            }
        }

    }

    // The objects get places in the center of the grid, but I want the Maps to store whole number integers for readability and flexibility later.
    // Ex. An object at world position (2.5, 0, 3.5) is at grid position (2, 0, 3) 
    private Vector3 FloorVector(Vector3 v)
    {
        return new Vector3(Mathf.Floor(v.x), 0, Mathf.Floor(v.z));
    }
}


