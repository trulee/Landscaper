using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIButtonLongPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{

    [SerializeField] private float holdTime = 1.0f;
    public UnityEvent onLongPress;
    public bool IsPressed = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        Invoke(nameof(TriggerLongPress), holdTime);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        CancelInvoke(nameof(TriggerLongPress));
        IsPressed = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CancelInvoke(nameof(TriggerLongPress));
        IsPressed = false;
    }

    private void TriggerLongPress()
    {
        onLongPress?.Invoke();
        IsPressed = true;
    }

    void Update()
    {
        if (IsPressed)
        {
            onLongPress?.Invoke();
        }
    }
}
