using UnityEngine;
using UnityEngine.EventSystems; // Required for UI check

public class CameraOrbit : MonoBehaviour
{
    public float rotationSpeed = 50f;
    private bool isDragging = false;
    private float previousMouseX;

    void Update()
    {
        // NEW: If the mouse is over a UI Button, stop the camera from stealing the click!
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // Start Dragging
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            previousMouseX = Input.mousePosition.x;
        }

        // Stop Dragging
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            float deltaX = Input.mousePosition.x - previousMouseX;
            transform.Rotate(Vector3.up, deltaX * rotationSpeed * Time.deltaTime);
            previousMouseX = Input.mousePosition.x;
        }
    }
}