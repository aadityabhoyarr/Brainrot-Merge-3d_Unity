using UnityEngine;
using UnityEngine.EventSystems; // Required for the new UI checks

public class AimAndShoot : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 50f;

    [Header("Shooting Settings")]
    public GameObject[] itemPrefabs;
    public Transform spawnArea;
    public float shootForce = 20f;

    [Header("Line Reference")]
    public LineTargeter targeter;

    private GameObject currentItem;
    private float previousMouseX;
    private bool isReloading = false;
    private bool isAiming = false;

    // NEW: The safety lock!
    private bool isButtonCooldown = false;

    [Header("Surprise Box Settings")]
    public GameObject surprisePrefab;
    public float surpriseInterval = 300f;
    private float surpriseTimer = 0f;
    private bool isSurpriseReady = false;

    void Start()
    {
        SpawnNewItem();
        if (targeter != null) targeter.SetVisibility(false);
    }

    void Update()
    {
        // 1. SAFETY LOCK: If we just clicked a power-up button, ignore everything!
        if (isButtonCooldown) return;

        // 2. MOBILE-SAFE UI CHECK: Stops clicks from bleeding through buttons
        if (IsPointerOverUI())
        {
            return;
        }

        // 3. SURPRISE TIMER LOGIC
        if (!isSurpriseReady)
        {
            surpriseTimer += Time.deltaTime;
            if (surpriseTimer >= surpriseInterval)
            {
                isSurpriseReady = true;
            }
        }

        // 4. THE EMPTY HANDS CHECK
        if (currentItem == null && !isReloading)
        {
            SpawnNewItem();
            return;
        }

        if (isReloading) return;

        // --- FIRING LOGIC ---

        // CLICK START: Start Aiming
        if (Input.GetMouseButtonDown(0))
        {
            isAiming = true;
            previousMouseX = Input.mousePosition.x;
            if (targeter != null) targeter.SetVisibility(true);
        }

        // HOLDING: Rotating/Aiming
        if (Input.GetMouseButton(0) && isAiming)
        {
            float deltaX = Input.mousePosition.x - previousMouseX;
            transform.Rotate(Vector3.up, deltaX * rotationSpeed * Time.deltaTime);
            previousMouseX = Input.mousePosition.x;
        }

        // RELEASE: Shoot
        if (Input.GetMouseButtonUp(0) && isAiming)
        {
            isAiming = false;
            if (targeter != null) targeter.SetVisibility(false);
            ShootItem();
        }
    }

    // NEW: Bulletproof UI check that works on PC AND Mobile phones!
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        // Check PC Mouse
        if (EventSystem.current.IsPointerOverGameObject()) return true;

        // Check Mobile Touches
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                if (EventSystem.current.IsPointerOverGameObject(Input.touches[i].fingerId))
                    return true;
            }
        }

        return false;
    }

    void SpawnNewItem()
    {
        if (isSurpriseReady && surprisePrefab != null)
        {
            currentItem = Instantiate(surprisePrefab, spawnArea.position, spawnArea.rotation);
            isSurpriseReady = false;
            surpriseTimer = 0f;
        }
        else
        {
            if (itemPrefabs.Length == 0) return;
            int randomIndex = Random.Range(0, itemPrefabs.Length);
            currentItem = Instantiate(itemPrefabs[randomIndex], spawnArea.position, spawnArea.rotation);
        }

        currentItem.transform.SetParent(spawnArea);
        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        isReloading = false;
    }

    void ShootItem()
    {
        if (currentItem != null)
        {
            currentItem.transform.SetParent(null);
            Rigidbody rb = currentItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.AddForce(-spawnArea.forward * shootForce, ForceMode.Impulse);
            }

            currentItem = null;
            isReloading = true;
            Invoke(nameof(SpawnNewItem), 0.5f);
        }
    }

    public void LoadPowerUp(GameObject powerUpPrefab)
    {
        if (currentItem != null)
        {
            Destroy(currentItem);
        }

        currentItem = Instantiate(powerUpPrefab, spawnArea.position, spawnArea.rotation);
        currentItem.transform.SetParent(spawnArea);

        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        isReloading = false;

        // --- THE FIX IS HERE ---
        // Force the aiming to cancel just in case you were dragging
        isAiming = false;
        if (targeter != null) targeter.SetVisibility(false);

        // Turn on the safety lock so the gun ignores inputs for a split second!
        isButtonCooldown = true;
        Invoke(nameof(UnlockControls), 0.25f);
    }

    // Turns the controls back on after the button click is fully finished
    private void UnlockControls()
    {
        isButtonCooldown = false;
    }
}