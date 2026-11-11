using UnityEngine;
using UnityEngine.InputSystem;

/// Places the camera on the upper hemisphere around a target.
/// Arrow keys rotate the camera while maintaining a fixed distance.
public class InteriorCamera : MonoBehaviour
{
    public Transform focusTarget;
    public Vector3 focusTargetOffset;
    public float distance = 10f;
    public float rotationSpeed = 90f; // degrees per second
    public float zoomSpeed; // meters per second, def 10
    public float moveSmoothing = 10f;

    [Header("Distance Limits")]
    public float minDistance;
    public float maxDistance;

    [Header("Pitch Limits")]
    [Tooltip("0 = horizon, 90 = directly overhead.")]
    [Range(0f, 90f)]
    public float minPitch = 5f;

    [Range(0f, 90f)]
    public float maxPitch = 85f;

    // Degrees
    public float yaw = 270f;
    public float pitch = 5f;

    private bool isEnabled = true;

    void Start()
    {
        if (focusTarget == null)
        {
            Debug.LogError("InteriorCamera: No focus target assigned.");
            enabled = false;
            return;
        }
        UpdateCameraPosition();
    }

    void Update()
    {
        if (!isEnabled)
        {
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;
        float zoom;

        if (Keyboard.current.leftArrowKey.isPressed)
            horizontal -= 1f;
        if (Keyboard.current.rightArrowKey.isPressed)
            horizontal += 1f;

        if (Keyboard.current.upArrowKey.isPressed)
            vertical += 1f;
        if (Keyboard.current.downArrowKey.isPressed)
            vertical -= 1f;

        float scroll = Mouse.current.scroll.ReadValue().y;
        zoom = Mathf.Clamp(-scroll, -1, 1);

        yaw += horizontal * rotationSpeed * Time.deltaTime % 360;
        pitch += vertical * rotationSpeed * Time.deltaTime;
        distance += zoom * zoomSpeed * Time.deltaTime;

        // Keep the camera on the upper hemisphere.
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        float yawRad = yaw * Mathf.Deg2Rad;
        float pitchRad = pitch * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            Mathf.Cos(pitchRad) * Mathf.Sin(yawRad),
            Mathf.Sin(pitchRad),
            Mathf.Cos(pitchRad) * Mathf.Cos(yawRad)
        ) * distance;

        Vector3 targetPosition = focusTarget.position + focusTargetOffset + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            moveSmoothing * Time.deltaTime);

        transform.LookAt(focusTarget.position + focusTargetOffset);
    }

    // Since the camera is moved by keyboard, use this to disable it when the keyboard should be used by other stuff
    public void SetCameraControlListener(bool enabled)
    {
        isEnabled = enabled;
    }
}

