using UnityEngine;

public class MergeItem : MonoBehaviour
{
    [Header("Merge Settings")]
    [Tooltip("The level of this item (e.g., 1 for A, 2 for B, 3 for C)")]
    public int itemLevel = 1;

    [Tooltip("Drag the upgraded prefab here")]
    public GameObject nextLevelPrefab;

    [Header("Visual Effects")]
    [Tooltip("Drag your particle system prefab here")]
    public GameObject mergeEffectPrefab; // Added this!

    // This prevents the double-spawn bug
    private bool hasMerged = false;

    void OnCollisionEnter(Collision collision)
    {
        // 1. Safety check
        if (hasMerged) return;

        // 2. Did we hit another merge item?
        MergeItem otherItem = collision.gameObject.GetComponent<MergeItem>();

        if (otherItem != null)
        {
            // 3. Are they the EXACT same level?
            if (otherItem.itemLevel == this.itemLevel && !otherItem.hasMerged)
            {
                // 4. Lock them down
                this.hasMerged = true;
                otherItem.hasMerged = true;

                // 5. Calculate the middle point between the two objects
                Vector3 spawnPosition = (this.transform.position + otherItem.transform.position) / 2f;

                // ---> NEW: Play the particle effect! <---
                if (mergeEffectPrefab != null)
                {
                    // Spawn the particle effect
                    GameObject effect = Instantiate(mergeEffectPrefab, spawnPosition, Quaternion.identity);

                    // Destroy the particle object after 2 seconds so it doesn't clutter your game and cause lag
                    Destroy(effect, 5f);
                }

                // 6. Spawn the upgraded item
                if (nextLevelPrefab != null)
                {
                    Instantiate(nextLevelPrefab, spawnPosition, Quaternion.identity);
                }

                // 7. Destroy both old objects
                Destroy(this.gameObject);
                Destroy(otherItem.gameObject);
            }
        }
    }
}