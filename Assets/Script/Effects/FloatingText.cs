using UnityEngine;
using TMPro; // Required for TextMeshPro

public class FloatingText : MonoBehaviour
{
    [Header("Animation Settings")]
    [Tooltip("How fast the text floats upwards")]
    public float moveSpeed = 2f;

    [Tooltip("How many seconds before it disappears")]
    public float destroyTime = 1.5f;

    [Tooltip("Adds a tiny random shift so multiple numbers don't perfectly overlap")]
    public Vector3 randomOffset = new Vector3(0.5f, 0, 0);

    private TextMeshPro textMesh;
    private float colorAlpha;
    private Transform mainCameraTransform;

    void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }

    void Start()
    {
        colorAlpha = textMesh.color.a;

        // Find the main camera so we can look at it
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        // Add a slight random shift to the spawn position
        transform.position += new Vector3(
            Random.Range(-randomOffset.x, randomOffset.x),
            Random.Range(-randomOffset.y, randomOffset.y),
            Random.Range(-randomOffset.z, randomOffset.z)
        );

        // Schedule the object to be destroyed automatically
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        // 1. Move the text smoothly upwards
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // 2. Always face the camera perfectly
        if (mainCameraTransform != null)
        {
            transform.LookAt(transform.position + mainCameraTransform.forward);
        }

        // 3. Smoothly fade out the text opacity
        if (textMesh != null)
        {
            colorAlpha -= Time.deltaTime / destroyTime;
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, colorAlpha);
        }
    }

    // This lets our MergeItem script tell the text what number to show!
    public void Setup(int scoreAmount)
    {
        if (textMesh == null) textMesh = GetComponent<TextMeshPro>();
        textMesh.text = "+" + scoreAmount.ToString();
    }
}