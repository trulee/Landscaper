using UnityEngine;
using UnityEngine.InputSystem;

// When the grass is clicked (outside of placement mode), cancel any selected item
public class TerrainClickHandler : MonoBehaviour, IClickable
{
    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    [SerializeField] private GameObject _deletionHighlightObject;

    public bool IsPathDeletionStarting = false;
    [SerializeField] private LayerMask layerMask; // Terrain. Use to find the point on the terrain that the mouse is pointing to.

    public Grid _grid;
    public PathPlacementManager pathPlacementManager;

    public void OnClick()
    {
        if (_selectedItemMenu.DeselectCurrentItem())
        { _selectedItemMenu.Hide(); }

        if (IsPathDeletionStarting)
        {
            IsPathDeletionStarting = false;
            pathPlacementManager.StartDeletionMode(_deletionHighlightObject.transform.position);
        }
    }

    public void StartPathDeletion()
    {
        IsPathDeletionStarting = true;
        _deletionHighlightObject.SetActive(true);
    }

    void Update()
    {
        if (IsPathDeletionStarting)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            Vector3 offsetFromCenter = new(0, _grid.cellSize.y / 2f, 0);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
            {
                _deletionHighlightObject.transform.position = _grid.GetCellCenterWorld(_grid.WorldToCell(hit.point)) - offsetFromCenter + new Vector3(0, 0.001f, 0);

            }
        }
    }

}
