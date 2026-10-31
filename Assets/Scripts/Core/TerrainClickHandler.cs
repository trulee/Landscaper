using UnityEngine;

// When the grass is clicked (outside of placement mode), cancel any selected item
public class TerrainClickHandler : MonoBehaviour, IClickable
{
    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    public void OnClick()
    {
        if (_selectedItemMenu.DeselectCurrentItem())
        { _selectedItemMenu.Hide(); }
    }

}
