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

    }

}
