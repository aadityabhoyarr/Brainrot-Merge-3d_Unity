using UnityEngine;
using System.Collections.Generic;
using System.Linq; // NEW: Required to sort items by level!

public class BombItem : MonoBehaviour
{
    [Tooltip("Exactly how many items will this bomb destroy?")]
    public int maxItemsToDestroy = 4;

    [Tooltip("The highest level item this bomb can destroy. Level 6 and up are safe!")]
    public int maxLevelToDestroy = 5;

    [Tooltip("Maximum number of coins this bomb can give out per explosion.")]
    public int maxCoinsToGive = 5;

    public GameObject explosionEffect;
    private bool hasExploded = false;

    void OnCollisionEnter(Collision collision)
    {
        // Don't explode while sitting inside the launcher!
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && rb.isKinematic) return;

        if (hasExploded) return;

        // Explode if it touches the floor or an item
        if (collision.gameObject.CompareTag("MergeItem"))
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;

        // Optional: Play a big explosion exactly where the bomb landed
        if (explosionEffect != null) Instantiate(explosionEffect, transform.position, Quaternion.identity);

        int coinsGivenSoFar = 0;

        // 1. Find EVERY item currently in the arena
        GameObject[] allItems = GameObject.FindGameObjectsWithTag("MergeItem");
        List<MergeItem> validItems = new List<MergeItem>();

        // 2. Filter out safe items and items still in the launcher
        foreach (GameObject obj in allItems)
        {
            MergeItem itemScript = obj.GetComponent<MergeItem>();
            Rigidbody itemRb = obj.GetComponent<Rigidbody>();

            if (itemScript != null && itemRb != null && !itemRb.isKinematic)
            {
                // Only consider items if they are level 5 or below
                if (itemScript.itemLevel <= maxLevelToDestroy)
                {
                    validItems.Add(itemScript);
                }
            }
        }

        // 3. NEW: Sort the list from lowest level to highest level!
        validItems = validItems.OrderBy(item => item.itemLevel).ToList();

        // Figure out how many we can destroy (Just in case there are fewer than 4 items on the board)
        int itemsToDestroyCount = Mathf.Min(maxItemsToDestroy, validItems.Count);

        // 4. Loop through ONLY the lowest items and destroy them
        for (int i = 0; i < itemsToDestroyCount; i++)
        {
            MergeItem targetItem = validItems[i];

            // Bonus: Play an explosion effect directly on the destroyed item so it looks awesome!
            if (explosionEffect != null) Instantiate(explosionEffect, targetItem.transform.position, Quaternion.identity);

            // Give the player the score they would get for merging it!
            if (ScoreManager.Instance != null)
            {
                int finalScoreEarned = ScoreManager.Instance.AddScore(targetItem.scoreRewarded);

                if (targetItem.floatingTextPrefab != null)
                {
                    Vector3 textSpawnPos = targetItem.transform.position + new Vector3(0, 1f, 0);
                    GameObject floatText = Instantiate(targetItem.floatingTextPrefab, textSpawnPos, Quaternion.identity);

                    FloatingText textScript = floatText.GetComponent<FloatingText>();
                    if (textScript != null)
                    {
                        textScript.Setup(finalScoreEarned);
                    }
                }
            }

            // Give Coins, but strictly cap it
            if (CoinManager.Instance != null && coinsGivenSoFar < maxCoinsToGive)
            {
                int coinsToGiveThisItem = Mathf.Min(targetItem.coinsRewarded, maxCoinsToGive - coinsGivenSoFar);
                CoinManager.Instance.RegisterMerge(coinsToGiveThisItem);
                coinsGivenSoFar += coinsToGiveThisItem;
            }

            // Destroy the item
            Destroy(targetItem.gameObject);
        }

        // Destroy the bomb itself
        Destroy(gameObject);
    }
}