using UnityEngine;

// When the grass is clicked (outside of placement mode), cancel any selected item
public class TerrainClickHandler : MonoBehaviour, IClickable
{
    [SerializeField] private SelectedItemMenu _selectedItemMenu;
    public void OnClick()
    {
        _selectedItemMenu.DeselectItem();
        _selectedItemMenu.Hide();
    }

}
