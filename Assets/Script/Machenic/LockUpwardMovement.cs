using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LockUpwardMovement : MonoBehaviour
{
    private Rigidbody rb;
    private float groundLevelY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Record the starting height so we know what "ground" is
        groundLevelY = transform.position.y;
    }

    void FixedUpdate()
    {
        // 1. KILL UPWARD VELOCITY
        // If the character is trying to move UP (velocity > 0), set it to 0.
        // This allows gravity (velocity < 0) to keep working.
        if (rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        }

        // 2. HARD CLAMP POSITION (Optional Safety)
        // If physics forces the character above its starting height, 
        // snap it back down immediately.
        if (transform.position.y > groundLevelY)
        {
            transform.position = new Vector3(transform.position.x, groundLevelY, transform.position.z);
        }
    }
}