using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class MagnetItem : MonoBehaviour
{
    public GameObject magnetEffect;

    [Header("Magnet Settings")]
    [Tooltip("Maximum level of items the magnet will target.")]
    public int maxLevelToMerge = 5;

    [Tooltip("How many pairs of items should the magnet merge at once?")]
    public int maxPairsToMerge = 2;

    [Header("Animation Settings")]
    [Tooltip("How fast do they slide across the floor to smash together?")]
    public float slideDuration = 0.35f;

    private bool hasTriggered = false;

    void OnCollisionEnter(Collision collision)
    {
        // Don't trigger while sitting inside the launcher
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null && rb.isKinematic) return;

        if (hasTriggered) return;

        if (collision.gameObject.CompareTag("MergeItem"))
        {
            TriggerMagnet();
        }
    }

    void TriggerMagnet()
    {
        hasTriggered = true;

        // Play the magnet landing effect
        if (magnetEffect != null) Instantiate(magnetEffect, transform.position, Quaternion.identity);

        GameObject[] allItems = GameObject.FindGameObjectsWithTag("MergeItem");
        List<MergeItem> validItems = new List<MergeItem>();

        foreach (GameObject obj in allItems)
        {
            MergeItem item = obj.GetComponent<MergeItem>();
            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (item != null && rb != null && !rb.isKinematic)
            {
                if (item.itemLevel <= maxLevelToMerge)
                {
                    validItems.Add(item);
                }
            }
        }

        var validGroups = validItems.GroupBy(i => i.itemLevel)
                                    .Where(g => g.Count() >= 2)
                                    .OrderBy(g => g.Key)
                                    .ToList();

        int pairsMerged = 0;

        foreach (var group in validGroups)
        {
            var itemsInGroup = group.ToList();

            for (int i = 0; i < itemsInGroup.Count - 1; i += 2)
            {
                if (pairsMerged >= maxPairsToMerge) break;

                MergeItem item1 = itemsInGroup[i];
                MergeItem item2 = itemsInGroup[i + 1];

                // Start the new Ground Smash animation!
                StartCoroutine(AnimateGroundSmash(item1, item2));

                pairsMerged++;
            }

            if (pairsMerged >= maxPairsToMerge) break;
        }

        // Hide the magnet
        GetComponent<Collider>().enabled = false;
        if (GetComponent<MeshRenderer>() != null) GetComponent<MeshRenderer>().enabled = false;

        // Destroy the magnet after the slide animation finishes
        Destroy(gameObject, slideDuration + 0.1f);
    }

    // THE NEW GROUND SMASH LOGIC
    IEnumerator AnimateGroundSmash(MergeItem item1, MergeItem item2)
    {
        // 1. Make them ghost through other items so they don't get blocked while sliding
        Rigidbody rb1 = item1.GetComponent<Rigidbody>();
        Rigidbody rb2 = item2.GetComponent<Rigidbody>();

        if (rb1 != null) { rb1.isKinematic = true; rb1.detectCollisions = false; }
        if (rb2 != null) { rb2.isKinematic = true; rb2.detectCollisions = false; }

        Vector3 startPos1 = item1.transform.position;
        Vector3 startPos2 = item2.transform.position;

        // 2. Find the exact middle point between them ON THE GROUND
        Vector3 midPoint = (startPos1 + startPos2) / 2f;

        float timer = 0f;

        // 3. Slide them violently together!
        while (timer < slideDuration)
        {
            // Safety check in case a bomb destroyed them while sliding
            if (item1 == null || item2 == null) yield break;

            timer += Time.deltaTime;
            float t = timer / slideDuration;

            // "Ease-In" math to make them accelerate towards each other
            float smoothT = t * t;

            item1.transform.position = Vector3.Lerp(startPos1, midPoint, smoothT);
            item2.transform.position = Vector3.Lerp(startPos2, midPoint, smoothT);

            yield return null;
        }

        // 4. THE MERGE
        if (item1 != null && item2 != null)
        {
            if (item1.nextLevelPrefab != null)
            {
                // Spawn the new item exactly where they crashed together
                Instantiate(item1.nextLevelPrefab, midPoint, Quaternion.identity);
            }

            // Give them score and floating text
            if (ScoreManager.Instance != null)
            {
                int finalScore = ScoreManager.Instance.AddScore(item1.scoreRewarded);
                if (item1.floatingTextPrefab != null)
                {
                    GameObject floatText = Instantiate(item1.floatingTextPrefab, midPoint + Vector3.up, Quaternion.identity);
                    FloatingText textScript = floatText.GetComponent<FloatingText>();
                    if (textScript != null) textScript.Setup(finalScore);
                }
            }

            // Destroy the old items
            Destroy(item1.gameObject);
            Destroy(item2.gameObject);
        }
    }
}