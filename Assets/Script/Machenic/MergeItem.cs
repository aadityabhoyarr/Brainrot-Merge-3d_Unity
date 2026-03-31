using UnityEngine;

public class MergeItem : MonoBehaviour
{
    [Header("Merge Settings")]
    public int itemLevel = 1;
    public GameObject nextLevelPrefab;

    [Header("Reward Settings")]
    [Tooltip("Coins given ONLY if this merge is part of a combo")]
    public int coinsRewarded = 10;

    [Tooltip("Score given for EVERY successful merge")]
    public int scoreRewarded = 20; 

    [Header("Visual Effects")]
    public GameObject mergeEffectPrefab;

    [Header("Visual Effects")]
    public GameObject floatingTextPrefab; // ADD THIS LINE!

    private bool hasMerged = false;

    void OnCollisionEnter(Collision collision)
    {
        if (hasMerged) return;

        if (collision.gameObject.TryGetComponent(out MergeItem otherItem))
        {
            if (otherItem.itemLevel == this.itemLevel && !otherItem.hasMerged)
            {
                this.hasMerged = true;
                otherItem.hasMerged = true;

                Vector3 spawnPosition = (this.transform.position + otherItem.transform.position) / 2f;

                if (mergeEffectPrefab != null)
                {
                    GameObject effect = Instantiate(mergeEffectPrefab, spawnPosition, Quaternion.identity);
                    Destroy(effect, 2f);
                }

                if (nextLevelPrefab != null)
                {
                    Instantiate(nextLevelPrefab, spawnPosition, Quaternion.identity);
                }

                // Give Combo Coins
                if (CoinManager.Instance != null)
                {
                    CoinManager.Instance.RegisterMerge(coinsRewarded);
                }

                // ---------------------------------------------------------
                // NEW: Get the Multiplied Score AND Spawn Floating Text
                // ---------------------------------------------------------
                int finalScoreEarned = scoreRewarded; // Default fallback

                if (ScoreManager.Instance != null)
                {
                    // Add the score and immediately save the multiplied result!
                    finalScoreEarned = ScoreManager.Instance.AddScore(scoreRewarded);
                }

                if (floatingTextPrefab != null)
                {
                    Vector3 textSpawnPos = spawnPosition + new Vector3(0, 1f, 0);
                    GameObject floatText = Instantiate(floatingTextPrefab, textSpawnPos, Quaternion.identity);

                    FloatingText textScript = floatText.GetComponent<FloatingText>();
                    if (textScript != null)
                    {
                        // Pass the MULTIPLIED score to the floating text!
                        textScript.Setup(finalScoreEarned);
                    }
                }

                Destroy(this.gameObject);
                Destroy(otherItem.gameObject);
            }
        }
    }
}