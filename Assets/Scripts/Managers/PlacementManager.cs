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
    private bool _isInventoryPlacement;
    [SerializeField] private LayerMask layerMask; // Terrain. Use to find the point on the terrain that the mouse is pointing to.
    [SerializeField] private LayerMask _placementBlockers; // Layers that block placement (buildings, items, etc.)
    [SerializeField] private Material _previewMaterial;
    [SerializeField] private Material _previewMaterialInvalid;

    [SerializeField] private GameObject _itemContainer;

    public Grid _grid;
    private float _rotation_speed = 1.5f;
    private bool _currentPlacementValid = true;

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

    // isInventoryPlacement = true if item is from inventory. False if it's from a store.
    public void StartPlacementMode(
        ItemData selectedData,
        bool isInventoryPlacement)
    {
        _selectedData = selectedData;
        _isInventoryPlacement = false;
        CreatePreviewItem();
        IsActive = true;
    }

    public void StartPlacementMode(ItemParent item)
    {
        _selectedData = item.GetItemData();
        _isInventoryPlacement = false;
        _currentPreviewObject = item.gameObject;
        IsActive = true;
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

    public ItemParent CreateNewObject(ItemData itemData)
    {
        GameObject obj = Instantiate(itemData.ItemPrefab, Vector3.zero, Quaternion.identity, _itemContainer.transform);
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
        _currentPreviewObject.GetComponent<ItemParent>().SetFootprintMaterial(isValid ? _previewMaterial : _previewMaterialInvalid);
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
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            Vector3 offsetFromCenter = new(_grid.cellSize.x / 2f, _grid.cellSize.y / 2f, _grid.cellSize.z / 2f);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                Vector3 gridPoint = _grid.GetCellCenterWorld(_grid.WorldToCell(hit.point)) - offsetFromCenter;
                // gridPoint.Scale(new Vector3(1, 0, 1)); // Setting y = 0 to match terrain. Need different logic later when I want to place items on other items
                // Move the preview object to the hit point
                bool isValid = false;
                if (_currentPreviewObject != null)
                {
                    _currentPreviewObject.transform.position = gridPoint;
                    isValid = IsPlacementValid(gridPoint);
                    UpdatePreviewMaterial(isValid);
                }

                // Rotate object with <> brackets keys
                if (Keyboard.current.shiftKey.isPressed)
                {
                    if (Keyboard.current.periodKey.isPressed)
                    {
                        if (_currentPreviewObject != null)
                        {
                            _currentPreviewObject.transform.Rotate(Vector3.up, -_rotation_speed);
                        }
                    }
                    if (Keyboard.current.commaKey.isPressed)
                    {
                        if (_currentPreviewObject != null)
                        {
                            _currentPreviewObject.transform.Rotate(Vector3.up, _rotation_speed);
                        }
                    }
                }
                else
                {
                    if (Keyboard.current.periodKey.wasPressedThisFrame)
                    {
                        if (_currentPreviewObject != null)
                        {
                            _currentPreviewObject.transform.RotateAround(_currentPreviewObject.transform.position + _selectedData.GetLocalRotationAxis(), Vector3.up, -90f);
                        }
                    }
                    if (Keyboard.current.commaKey.wasPressedThisFrame)
                    {
                        if (_currentPreviewObject != null)
                        {
                            _currentPreviewObject.transform.RotateAround(_currentPreviewObject.transform.position + _selectedData.GetLocalRotationAxis(), Vector3.up, 90f);
                        }
                    }
                }

                // NOTE IM HIDING THIS BC IDK IF I WANT THIS TO WORK THIS WAY
                // If the player right clicks, cancel placement mode
                // if (Mouse.current.rightButton.wasPressedThisFrame)
                // {
                //     CancelPlacementMode();
                // }

                // If the player clicks, finalize placement (only if valid)
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    if (isValid)
                    {
                        if (Keyboard.current.shiftKey.isPressed)
                        {
                            PlacementPostProcessing(_currentPreviewObject);
                            CreatePreviewItem();
                        }
                        else
                        {
                            StartCoroutine(EndPlacementMode());
                            PlacementPostProcessing(_currentPreviewObject);
                        }

                        // _f = GameObject.FindGameObjectWithTag("itemContainer");

                    }
                }
            }
        }
    }

    private void PlacementPostProcessing(GameObject placedObject)
    {
        ItemParent placedItemParent = placedObject.GetComponent<ItemParent>();
        placedItemParent.OnSetPlacement();


        // Enable Interactions

        // Do any extra processing (KEEP THIS)
        // foreach (IPlaceable p in placedObject.GetComponents<IPlaceable>())
        // {
        //     p.SetUpPostPlacement();
        // }
    }

    public GameObject GetItemContainer()
    {
        return _itemContainer;
    }
}