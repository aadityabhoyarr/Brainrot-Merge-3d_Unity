using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineTargeter : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform centerTarget;

    private LineRenderer line;

    // OPTIMIZATION: Changed Start to Awake so it initializes before AimAndShoot tries to use it.
    void Awake()
    {
        line = GetComponent<LineRenderer>();
        SetVisibility(false);
    }

    void LateUpdate()
    {
        if (line.enabled && player != null && centerTarget != null)
        {
            line.SetPosition(0, player.position);
            line.SetPosition(1, centerTarget.position);
        }
    }

    public void SetVisibility(bool isVisible)
    {
        // Safer check just in case
        if (line == null) line = GetComponent<LineRenderer>();
        line.enabled = isVisible;
    }
}