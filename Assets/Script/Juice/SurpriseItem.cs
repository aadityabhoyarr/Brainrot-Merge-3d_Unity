using UnityEngine;

public class SurpriseItem : MonoBehaviour
{
    private bool hasLanded = false;

    void OnCollisionEnter(Collision collision)
    {
        // Make sure it only triggers the panel once!
        if (hasLanded) return;

        // NEW: Check if the object we hit is actually a MergeItem!
        if (collision.gameObject.CompareTag("MergeItem"))
        {
            hasLanded = true;

            // Tell the Panel Manager to pop open the UI!
            if (SurprisePanelManager.Instance != null)
            {
                SurprisePanelManager.Instance.OpenPanel();
            }

            // Destroy the surprise box so it doesn't clutter up the merge arena
            Destroy(gameObject);
        }
    }
}