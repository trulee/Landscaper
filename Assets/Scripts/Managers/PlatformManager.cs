using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.ProBuilder;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance { get; private set; }
    [SerializeField] private int LengthX;
    [SerializeField] private int LengthY;
    [SerializeField] private GameObject _visibleGrid;
    [SerializeField] private GameObject _terrainPlane; // Plane has pivot in center instead of corner, so i have to move it separately

    [SerializeField] private GameObject _cameraFocus;
    [SerializeField] private PolyShape _platform;
    private LevelData _levelData;

    public Dictionary<Vector3, GridData> gridState = new(); // Stores occupied blocks of the grid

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
        _terrainPlane.transform.position = center + new Vector3(0, 0.1f, 0);

        _platform.transform.localScale = new(levelData.LengthX / 10f, 1, levelData.LengthZ / 10f); // default scale is 10x10 grid
        _terrainPlane.transform.localScale = new(levelData.LengthX / 10f, 1, levelData.LengthZ / 10f);

    }

    [ContextMenu("Print grid")]
    public void CustomPrintGrid()
    {
        foreach (Vector3 pos in gridState.Keys)
        {
            Debug.Log(pos);
        }
    }

    [ContextMenu("Print platform points")]
    public void PrintPolyShape()
    {
        foreach (Vector3 pos in _platform.controlPoints)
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
        List<Vector3> takenSpots = itemParent.GetGridPositionsOccupiedByObject(pos);

        return !takenSpots.Any(
            position =>
                position.x >= _levelData.LengthX ||
                position.z >= _levelData.LengthZ ||
                position.x < 0 ||
                position.z < 0 ||
                gridState.ContainsKey(position)
            );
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
            if (GetItemAtLocation(p) == itemParent) gridState.Remove(p);
        }
    }

    public ItemParent GetItemAtLocation(Vector3 pos)
    {
        gridState.TryGetValue(pos, out GridData data);
        return data?.Item;
    }


}

[Serializable]
public class GridData
{
    public ItemParent Item;
}
