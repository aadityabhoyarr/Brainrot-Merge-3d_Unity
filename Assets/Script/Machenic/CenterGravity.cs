using UnityEngine;

public class CenterGravity : MonoBehaviour
{
    public float pullForce = 15f;

    // This function runs automatically on any Rigidbody inside the trigger area
    void OnTriggerStay(Collider other)
    {
        // Make sure we are only pulling the playable items!
        if (other.CompareTag("MergeItem"))
        {
            Rigidbody rb = other.attachedRigidbody;
            if (rb != null)
            {
                // Calculate the direction from the item to this center pole
                Vector3 directionToCenter = transform.position - other.transform.position;

                // We only want to pull them inward, not up or down, so we flatten the Y axis
                directionToCenter.y = 0;

                // Apply the magnetic pull!
                rb.AddForce(directionToCenter.normalized * pullForce * Time.fixedDeltaTime, ForceMode.VelocityChange);
            }
        }
    }
}