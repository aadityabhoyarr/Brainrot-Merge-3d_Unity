using UnityEngine;

public class AimAndShoot : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 50f;

    [Header("Shooting Settings")]
    public GameObject[] itemPrefabs;
    public Transform spawnArea;
    public float shootForce = 20f;

    private GameObject currentItem;
    private float previousMouseX;

    void Start()
    {
        // Prepare the first item immediately
        SpawnNewItem();
    }

    void Update()
    {
        // 1. CLICK / TOUCH START
        if (Input.GetMouseButtonDown(0))
        {
            previousMouseX = Input.mousePosition.x;

            // If for some reason we don't have an item, spawn one
            if (currentItem == null) SpawnNewItem();
        }

        // 2. HOLDING / DRAGGING (The Aiming Phase)
        if (Input.GetMouseButton(0))
        {
            float deltaX = Input.mousePosition.x - previousMouseX;

            // Rotate the Holder (which moves the Camera and the SpawnArea)
            transform.Rotate(Vector3.up, deltaX * rotationSpeed * Time.deltaTime);

            previousMouseX = Input.mousePosition.x;
        }

        // 3. RELEASE (The Shooting Phase)
        if (Input.GetMouseButtonUp(0))
        {
            ShootItem();
        }
    }

    void SpawnNewItem()
    {
        if (itemPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, itemPrefabs.Length);

        // Spawn the item at the spawnArea (which is a child of the camera)
        currentItem = Instantiate(itemPrefabs[randomIndex], spawnArea.position, spawnArea.rotation);

        // Make it a child of the spawnArea so it moves perfectly with the camera while aiming
        currentItem.transform.SetParent(spawnArea);

        // Turn off physics while it's being held/aimed
        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }

    void ShootItem()
    {
        if (currentItem != null)
        {
            // Detach it from the camera so it stays in the world when shot
            currentItem.transform.SetParent(null);

            Rigidbody rb = currentItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;

                // CHANGED HERE: Added a minus sign to shoot backwards!
                rb.AddForce(-spawnArea.forward * shootForce, ForceMode.Impulse);
            }

            currentItem = null;

            // Wait a moment before spawning the next one so the player can see the shot
            Invoke("SpawnNewItem", 0.5f);
        }
    }
}