using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FencePlacementManager : MonoBehaviour
{
    [SerializeField] private GameObject VertexSelectHighlight;
    public Vector3 _startPoint;
    public Vector3 _endPoint;
    public bool IsPointSelection = false; // Choosing the point to start placement or deletion
    public bool IsPlacementPending = false;
    public bool IsDeletionPending = false;
    public bool IsPlacementActive = false; // Placing fences from startPoint to EndPoint
    public bool IsDeletionActive = false; // Deleting fences from startPoint to End Point
    public ItemData _currentItemData;

    [SerializeField] private GameObject _fenceContainer;
    private List<GameObject> _previewObjects = new();

    private Quaternion HorizontalAngle = Quaternion.identity;
    private Quaternion VerticalAngle = Quaternion.Euler(new Vector3(0, -90, 0));

    public void StartSelectionMode(ItemData itemData)
    {
        IsPointSelection = true;
        IsPlacementActive = false;
        IsDeletionActive = false;
        _currentItemData = itemData;
        _previewObjects.Clear();

        VertexSelectHighlight.SetActive(true);
    }

    public void StartPlacementMode()
    {
        IsPointSelection = false;
        IsPlacementActive = true;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;

        _endPoint = _startPoint;
    }

    public void StartDeletionMode()
    {
        IsPointSelection = false;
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

    public void CancelPlacementMode()
    {
        IsPointSelection = false;
        IsPlacementActive = false;
        IsDeletionActive = false;

        IsPlacementPending = false;
        IsDeletionPending = false;

        VertexSelectHighlight.SetActive(false);

    }

    private System.Collections.IEnumerator EndPlacementMode()
    {
        yield return null; // Waits exactly 1 frame
        CancelPlacementMode();
    }

    void Update()
    {
        if (IsPointSelection)
        {
            Vector3? point = MouseToGridPoint();
            if (point != null)
            {
                VertexSelectHighlight.transform.position = point.Value;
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
                    StartCoroutine(EndPlacementMode());
                }
            }
        }
        else if ((IsPlacementActive || IsDeletionActive) && Mouse.current.leftButton.isPressed)
        {
            Vector3? point = GetEndPoint();
            if (point != null)
            {
                VertexSelectHighlight.transform.position = point.Value;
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

        if (Mouse.current.rightButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject())
        {
            StartCoroutine(EndPlacementMode());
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
                _previewObjects[index].SetActive(true);

                _previewObjects[index].transform.position = new Vector3(x, 0, z);
                _previewObjects[index].transform.localRotation = _startPoint.x == _endPoint.x ? VerticalAngle : HorizontalAngle;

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

    }

    private void FinishSelection()
    {
        foreach (var fence in _previewObjects)
        {
            if (!fence.activeSelf)
            {
                Destroy(fence);
            }
        }

        // Reset state
        SetPlacementPending();
        StartSelectionMode(_currentItemData);
    }

    private void FinishDeletion()
    {

    }


    // Round to the corners of the grid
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

    private void CreatePreviewItem()
    {
        GameObject obj = Instantiate(_currentItemData.ItemPrefab, Vector3.down * 50, Quaternion.identity, _fenceContainer.transform);
        // ItemParent itemParent = obj.GetComponent<ItemParent>();
        // itemParent.Init(_currentItemData);
        _previewObjects.Add(obj);
    }

    private void UpdateFencePreviewCount(int total)
    {
        while (_previewObjects.Count < total)
        {
            CreatePreviewItem();
        }
    }
}