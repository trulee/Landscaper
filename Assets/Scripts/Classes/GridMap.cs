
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
    public Dictionary<Vector3, GridData> gridState = new(); // Stores occupied blocks of the grid

    public void AddItemToGrid(Vector3 pos, ItemParent itemParent)
    {
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(pos))
        {
            gridState.TryGetValue(pos, out GridData d);
            if (d != null)
            {
                d.Item = itemParent;
            }
            else
            {
                gridState.Add(pos, new GridData() { Item = itemParent });
            }
        }
    }

    public void RemoveItemFromGrid(ItemParent itemParent)
    {
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(itemParent.transform.position))
        {
            if (GetItemAtLocation(p) == itemParent) gridState.Remove(p);
        }
    }

    public bool IsPositionAvailable(Vector3 pos, ItemParent itemParent, LevelData levelData)
    {
        List<Vector3> takenSpots = itemParent.GetGridPositionsOccupiedByObject(pos);

        return !takenSpots.Any(
            position =>
                position.x >= levelData.LengthX ||
                position.z >= levelData.LengthZ ||
                position.x < 0 ||
                position.z < 0 ||
                gridState.ContainsKey(position)
            );
    }

    public ItemParent GetItemAtLocation(Vector3 pos)
    {
        gridState.TryGetValue(pos, out GridData data);
        return data?.Item;
    }

    public void DeleteAllFromSelection(Vector2 startCell, Vector2 endCell)
    {

    }
}


