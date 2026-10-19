using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance { get; private set; }
    [SerializeField] private int LengthX;
    [SerializeField] private int LengthY;
    [SerializeField] private GameObject _visibleGrid;
    [SerializeField] public Dictionary<Vector3, GridData> gridState = new(); // Stores occupied blocks of the grid

    void Awake()
    {
        // Enforce the Singleton rule: there can only ever be ONE TimeManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {

    }

    [ContextMenu("Print grid")]
    public void CustomPrintGrid()
    {
        foreach (Vector3 pos in gridState.Keys)
        {
            Debug.Log(pos);
        }
    }

    public void SetGridVisibility(bool isVisible)
    {
        _visibleGrid.SetActive(isVisible);
    }

    public bool IsPositionAvailable(Vector3 pos, ItemParent itemParent)
    {
        return !itemParent.GetGridPositionsOccupiedByObject(pos).Any(position => gridState.ContainsKey(position));
    }

    public void AddItemToGrid(Vector3 pos, ItemParent itemParent)
    {
        GridData data = new() { Item = itemParent };
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(pos))
        {
            gridState.Add(p, data);
        }
    }

    public void RemoveItemFromGrid(ItemParent itemParent)
    {
        foreach (Vector3 p in itemParent.GetGridPositionsOccupiedByObject(itemParent.transform.position))
        {
            gridState.Remove(p);
        }
    }

    public ItemParent GetItemAtLocation(Vector3 pos)
    {
        return gridState[pos]?.Item;
    }


}

[Serializable]
public class GridData
{
    public ItemParent Item;
}
