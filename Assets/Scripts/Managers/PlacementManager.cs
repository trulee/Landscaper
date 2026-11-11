using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.AI;
using System.Linq;
using System.Collections.Generic;

// Listener and manager for placing items/buildings in the scene
public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance { get; private set; }

    public bool IsActive = false;
    private ItemData _selectedData;
    private GameObject _currentPreviewObject;
    [SerializeField] private LayerMask layerMask; // Terrain. Use to find the point on the terrain that the mouse is pointing to.
    [SerializeField] private LayerMask _placementBlockers; // Layers that block placement (water etc.)

    [SerializeField] private GameObject _itemContainer;
    [SerializeField] private GameObject _pathContainer;
    [SerializeField] private PathPlacementManager _pathPlacementManager;
    [SerializeField] public FencePlacementManager _fencePlacementManager;

    public Grid _grid;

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

    public void StartPlacementMode(
        ItemData selectedData)
    {
        _selectedData = selectedData;
        CreatePreviewItem();
        IsActive = true;
        UIManager.Instance.HideCatalog();
    }

    public void StartPlacementMode(ItemParent item)
    {
        _selectedData = item.GetItemData();
        _currentPreviewObject = item.gameObject;
        IsActive = true;
        UIManager.Instance.HideCatalog();
    }

    public void CancelPlacementMode()
    {
        if (_currentPreviewObject != null)
        {
            Destroy(_currentPreviewObject);
        }

        StartCoroutine(EndPlacementMode());
    }

    private System.Collections.IEnumerator EndPlacementMode()
    {
        yield return null; // Waits exactly 1 frame
        IsActive = false;
    }

    // Helper that ALL item instantiation should go through.
    public ItemParent CreateNewObject(ItemData itemData)
    {
        GameObject obj = Instantiate(itemData.ItemPrefab, Vector3.down * 50, Quaternion.identity, itemData.IsPath ? _pathContainer.transform : _itemContainer.transform);
        ItemParent itemParent = obj.GetComponent<ItemParent>();
        itemParent.Init(itemData);

        return itemParent;
    }
    private void CreatePreviewItem()
    {
        // Create preview object

        _currentPreviewObject = CreateNewObject(_selectedData).gameObject;
        // List<NavMeshObstacle> nmChildren = _currentPreviewObject.GetComponentsInChildren<NavMeshObstacle>().ToList();
        // List<Renderer> renderers = _currentPreviewObject.GetComponentsInChildren<Renderer>().ToList();
        // foreach (NavMeshObstacle child in nmChildren)
        // {
        //     child.enabled = false;
        // }
        // foreach (Renderer r in renderers)
        // {
        //     r.material = _previewMaterial;
        // }
    }

    private bool IsPlacementValid(Vector3 position)
    {
        return PlatformManager.Instance.IsPositionAvailable(position, _currentPreviewObject.GetComponent<ItemParent>());

    }

    private void UpdatePreviewMaterial(bool isValid)
    {
        _currentPreviewObject.GetComponent<ItemParent>().SetFootprintMaterial(isValid);
        // if (_currentPlacementValid == isValid) return;
        // _currentPlacementValid = isValid;
        // Material materialToUse = isValid ? _previewMaterial : _previewMaterialInvalid;
        // List<Renderer> renderers = _currentPreviewObject.GetComponentsInChildren<Renderer>().ToList();
        // foreach (Renderer r in renderers)
        // {
        //     r.material = materialToUse;
        // }
    }

    void Update()
    {
        // Let the player select where on the terrain the new object will go by showing where the mouse is in the world and allowing them to click to place it. Only do this if we're in placement mode.
        if (IsActive && !EventSystem.current.IsPointerOverGameObject())
        {
            // Get mouse coordinates in world
            Vector3? maybeGridPoint = PlatformManager.Instance.GetMouseToTerrainGridCenter();
            if (maybeGridPoint != null)
            {
                Vector3 gridPoint = (Vector3)maybeGridPoint;
                // Move the preview object to the hit point
                bool isValid = false;
                if (_currentPreviewObject != null)
                {
                    _currentPreviewObject.transform.position = gridPoint;
                    isValid = IsPlacementValid(gridPoint);
                    UpdatePreviewMaterial(isValid);
                }

                // Rotate object with <> brackets keys
                // if (Keyboard.current.periodKey.wasPressedThisFrame)
                // {
                //     if (_currentPreviewObject != null)
                //     {
                //         _currentPreviewObject.transform.Rotate(Vector3.up, -_rotation_speed);
                //     }
                // }
                // if (Keyboard.current.commaKey.wasPressedThisFrame)
                // {
                //     if (_currentPreviewObject != null)
                //     {
                //         _currentPreviewObject.transform.Rotate(Vector3.up, _rotation_speed);
                //     }
                // }


                // If the player right clicks, cancel placement mode
                if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    CancelPlacementMode();
                }

                // If the player clicks, finalize placement (only if valid)
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    if (_selectedData.IsPath)
                    {
                        Debug.Log("Setting first tile");
                        StartCoroutine(EndPlacementMode());
                        _pathPlacementManager.StartPlacementMode(_currentPreviewObject, _selectedData, gridPoint);
                        return;
                    }
                    if (isValid)
                    {
                        if (Keyboard.current.shiftKey.isPressed)
                        {
                            PlacementPostProcessing(_currentPreviewObject);
                            float rotation = _currentPreviewObject.GetComponent<ItemParent>().GetRotation();
                            // Create another item when shift is being held
                            CreatePreviewItem();
                            // Set to match rotation
                            _currentPreviewObject.GetComponent<ItemParent>().SetRotation(rotation);
                        }
                        else
                        {
                            StartCoroutine(EndPlacementMode());
                            PlacementPostProcessing(_currentPreviewObject);
                        }
                    }
                }
            }
        }
    }

    private void PlacementPostProcessing(GameObject placedObject)
    {
        ItemParent placedItemParent = placedObject.GetComponent<ItemParent>();
        placedItemParent.OnSetPlacement();
    }

    public GameObject GetItemContainer()
    {
        return _itemContainer;
    }

    public GameObject GetPathContainer()
    {
        return _pathContainer;
    }
}