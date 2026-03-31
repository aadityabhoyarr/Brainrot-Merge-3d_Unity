using UnityEngine;

public class LevelUpItem : MonoBehaviour
{
    public GameObject upgradeEffect; // Optional particle effect
    private bool hasTriggered = false;

    void OnCollisionEnter(Collision collision)
    {

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && rb.isKinematic) return;
        if (hasTriggered) return;

        // Check if we hit a mergeable item!
        if (collision.gameObject.TryGetComponent(out MergeItem hitItem))
        {
            hasTriggered = true;

            // If the item has a next level, spawn it!
            if (hitItem.nextLevelPrefab != null)
            {
                Instantiate(hitItem.nextLevelPrefab, hitItem.transform.position, hitItem.transform.rotation);

                if (upgradeEffect != null)
                    Instantiate(upgradeEffect, hitItem.transform.position, Quaternion.identity);
            }

            // Destroy the original item and this power-up
            Destroy(hitItem.gameObject);
            Destroy(gameObject);
        }
    }
}