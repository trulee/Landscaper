using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;


// Click listener 
public class ClickInputManager : MonoBehaviour
{
    [SerializeField] private LayerMask clickableLayers; // Clickable
    [SerializeField] private PlacementManager placementManager;

    private Camera _mainCamera;

    void Start()
    {
        _mainCamera = Camera.main;
    }

    void Update()
    {
        // 1. Only run logic if the left mouse button was clicked THIS frame and PlacementManager is not active
        if (!placementManager.IsActive() && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // 2. Performance & UX Check: Don't select objects if the player is clicking on UI
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            PerformSelection();
        }
    }

    // Get whatever was clicked (IClickable) and call OnClick()
    private void PerformSelection()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, clickableLayers))
        {
            if (hit.collider.TryGetComponent(out IClickable clickableObject))
            {
                clickableObject.OnClick();
            }
        }
    }

    public void SetCamera(Camera camera)
    {
        _mainCamera = camera;
    }
}
