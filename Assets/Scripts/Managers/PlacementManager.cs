using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


// Listener and manager for placing items/buildings in the scene
public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance { get; private set; }

    // private ItemData _selectedData;
    [SerializeField] private LayerMask layerMask; // Terrain. Use to find the point on the terrain that the mouse is pointing to.
    [SerializeField] private LayerMask _placementBlockers; // Layers that block placement (water etc.)

    [Header("Containers")]
    [SerializeField] private GameObject _itemContainer;
    [SerializeField] private GameObject _pathContainer;
    [SerializeField] private GameObject _fenceContainer;

    [Header("Modes")]
    public PlacementMode _currentMode = PlacementMode.None;
    private PathPlacementManager _pathPlacementManager;
    private FencePlacementManager _fencePlacementManager;
    private ItemPlacementManager _itemPlacementManager;

    [SerializeField] private GameObject _vertexSelectHighlight;
    [SerializeField] private GameObject _cellSelectHighlight;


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

    void Start()
    {
        _itemPlacementManager = new();
        _fencePlacementManager = new(_vertexSelectHighlight);
        _pathPlacementManager = new(_cellSelectHighlight);
    }
    public void StartPlacementMode(
        ItemData selectedData)
    {
        if (selectedData.IsWall())
        {
            _currentMode = PlacementMode.Fence;
            _fencePlacementManager.StartSelectionMode(selectedData);
        }
        else if (selectedData.IsFloor() || selectedData.IsWater())
        {
            _currentMode = PlacementMode.Path;
            _pathPlacementManager.StartSelectionMode(selectedData);
        }
        else
        {
            _currentMode = PlacementMode.Item;
            _itemPlacementManager.StartPlacementMode(selectedData);
        }

        UIManager.Instance.HideCatalog();
    }

    public void StartPathDeletion()
    {
        EndPlacementMode();
        _currentMode = PlacementMode.Path;
        _pathPlacementManager.StartSelectionMode(null);

        UIManager.Instance.HideCatalog();
    }

    public void StartFenceDeletion()
    {
        EndPlacementMode();
        _currentMode = PlacementMode.Fence;
        _fencePlacementManager.StartSelectionMode(null);

        UIManager.Instance.HideCatalog();
    }

    // Used for moving an existing item
    public void StartPlacementMode(ItemParent item)
    {
        _itemPlacementManager.StartMoveItemMode(item);
        _currentMode = PlacementMode.Item;
        UIManager.Instance.HideCatalog();
    }

    public void CancelPlacementMode()
    {
        StartCoroutine(EndPlacementModeWithDelay());
    }

    // End placement mode on a delay so that clicking to place doesn't also trigger clicking to select at the exact same time
    private System.Collections.IEnumerator EndPlacementModeWithDelay()
    {
        yield return null; // Waits exactly 1 frame
        EndPlacementMode();
    }

    private void EndPlacementMode()
    {
        _currentMode = PlacementMode.None;
        _itemPlacementManager.ResetState();
        _fencePlacementManager.ResetState();
        _pathPlacementManager.ResetState();
    }

    // Helper that ALL item item creation should go through.
    public ItemParent CreateNewObject(ItemData itemData)
    {
        GameObject obj = Instantiate(itemData.ItemPrefab, Vector3.down * 50, Quaternion.identity, itemData.IsFloor() ? _pathContainer.transform : _itemContainer.transform);
        ItemParent itemParent = obj.GetComponent<ItemParent>();
        itemParent.Init(itemData);

        return itemParent;
    }

    public bool IsActive()
    {
        return _currentMode != PlacementMode.None;
    }


    void Update()
    {
        // Let the player select where on the terrain the new object will go by showing where the mouse is in the world and allowing them to click to place it. Only do this if we're in placement mode.
        if (IsActive() && !EventSystem.current.IsPointerOverGameObject())
        {
            switch (_currentMode)
            {
                case PlacementMode.Item:
                    _itemPlacementManager.UpdateImpl();
                    break;
                case PlacementMode.Path:
                    _pathPlacementManager.UpdateImpl();
                    break;
                case PlacementMode.Fence:
                    _fencePlacementManager.UpdateImpl();
                    break;
                case PlacementMode.None:
                    Debug.LogError("This should never happen. PlacementMode is none but its Update() is running.");
                    break;
            }

            if (Mouse.current.rightButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject())
            {
                CancelPlacementMode();
            }
        }
    }

    public GameObject GetItemContainer()
    {
        return _itemContainer;
    }

    public GameObject GetPathContainer()
    {
        return _pathContainer;
    }

    public GameObject GetFenceContainer()
    {
        return _fenceContainer;
    }
}