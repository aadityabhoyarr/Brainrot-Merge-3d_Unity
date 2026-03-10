using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public float rotationSpeed = 50f;
    private bool isDragging = false;
    private float previousMouseX;

    void Update()
    {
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

        // Spin the Camera Holder like a turntable
        if (isDragging)
        {
            float deltaX = Input.mousePosition.x - previousMouseX;

            // Rotate around the Y axis
            transform.Rotate(Vector3.up, deltaX * rotationSpeed * Time.deltaTime);

            previousMouseX = Input.mousePosition.x;
        }
    }
}