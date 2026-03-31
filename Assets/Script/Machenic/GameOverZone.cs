using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverZone : MonoBehaviour
{
    [Header("Game Over Settings")]
    [Tooltip("Drag your center pole here")]
    public Transform centerPole;

    [Tooltip("How far from the center until you lose?")]
    public float maxAllowedDistance = 6.0f;

    [Tooltip("How many seconds can items survive outside before you lose?")]
    public float gracePeriod = 3.0f;

    [Header("Visual Warning Settings")]
    [Tooltip("Drag the SpriteRenderer of your boundary circle here")]
    public SpriteRenderer boundarySprite;

    [Tooltip("How fast should the red line flash?")]
    public float flickerSpeed = 8f;

    // The default and danger colors
    private Color normalColor = new Color(0f, 0f, 0f, 0.5f); // Black with 50% opacity
    private Color dangerColor = new Color(1f, 0f, 0f, 1f);   // Red with 100% opacity
    private Color dangerFadedColor = new Color(1f, 0f, 0f, 0.2f); // Faint red for the flicker

    // This keeps track of how long an item has been out of bounds
    private float outOfBoundsTimer = 0f;
    private bool isAnyItemOutside = false;

    // Optimization: We check for items 4 times a second, not every frame
    private float checkInterval = 0.25f;
    private float timeSinceLastCheck = 0f;

    void Start()
    {
        // Set the boundary to its default black/50% state when the game starts
        if (boundarySprite != null)
        {
            boundarySprite.color = normalColor;
        }
    }

    void Update()
    {
        if (centerPole == null) return;

        // 1. OPTIMIZED CHECK: Scan the arena every 0.25 seconds
        timeSinceLastCheck -= Time.deltaTime;
        if (timeSinceLastCheck <= 0f)
        {
            isAnyItemOutside = CheckIfAnyItemIsOutside();
            timeSinceLastCheck = checkInterval; // Reset the scanner timer
        }

        // 2. THE 3-SECOND TIMER & VISUAL LOGIC
        if (isAnyItemOutside)
        {
            // At least one item is outside! Start counting up...
            outOfBoundsTimer += Time.deltaTime;

            // Make the boundary flicker like an alarm!
            if (boundarySprite != null)
            {
                // PingPong smoothly bounces between 0 and 1 based on time and speed
                float flickerValue = Mathf.PingPong(Time.time * flickerSpeed, 1f);

                // Blend between solid red and faint red based on the bouncing value
                boundarySprite.color = Color.Lerp(dangerColor, dangerFadedColor, flickerValue);
            }

            if (outOfBoundsTimer >= gracePeriod)
            {
                TriggerGameOver();
            }
        }
        else
        {
            // All items are safely inside! 
            outOfBoundsTimer = 0f;

            // Instantly snap the boundary back to normal
            if (boundarySprite != null)
            {
                boundarySprite.color = normalColor;
            }
        }
    }

    bool CheckIfAnyItemIsOutside()
    {
        GameObject[] items = GameObject.FindGameObjectsWithTag("MergeItem");

        foreach (GameObject item in items)
        {
            Rigidbody rb = item.GetComponent<Rigidbody>();

            // Ignore the item currently loaded in the "gun"
            if (rb != null && rb.isKinematic) continue;

            Vector3 itemPos = item.transform.position;
            Vector3 centerPos = centerPole.position;
            itemPos.y = 0;
            centerPos.y = 0;

            float distance = Vector3.Distance(itemPos, centerPos);

            if (distance > maxAllowedDistance)
            {
                // THE FIX: Is this a freshly shot item flying in?
                // Grab the velocity of the item
                Vector3 velocity = rb.linearVelocity;
                velocity.y = 0; // Ignore up/down bouncing

                // Calculate which way it is moving relative to the center
                Vector3 directionFromCenter = itemPos - centerPos;
                bool isMovingTowardsCenter = Vector3.Dot(directionFromCenter, velocity) < 0f;

                // If it is moving towards the center and has a decent speed, it's just flying in. Give it a free pass!
                if (isMovingTowardsCenter && velocity.magnitude > 2f)
                {
                    continue;
                }

                // If it isn't flying in, it means a piled-up item was pushed out! Sound the alarm!
                return true;
            }
        }

        return false;
    }

    void TriggerGameOver()
    {
        Debug.Log("BINDOOOOOOO! Game Over.");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmos()
    {
        if (centerPole != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(centerPole.position, maxAllowedDistance);
        }
    }
}