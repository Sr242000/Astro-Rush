using UnityEngine;

// Shrinks and grows
[RequireComponent(typeof(Rigidbody))]
public class PulsingPlatform : MonoBehaviour
{
    [Tooltip("Smallest size as a fraction of the normal size (0.4 = 40%)")]
    [Range(0.1f, 1f)] public float smallestSize = 0.4f;

    [Tooltip("Seconds to shrink and grow back once")]
    [Min(0.1f)] public float cycleTime = 4f;

    [Range(0f, 1f)] public float startOffset = 0f;

    [Header("Which sides change size (the platform's own axes)")]
    public bool changeX = true;
    public bool changeY = false;
    public bool changeZ = false;

    private Rigidbody rb;
    private Vector3 startScale;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startScale = transform.localScale;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        // Cos starts at 1, so the platform starts at full size
        float wave = (Mathf.Cos((timer / cycleTime + startOffset) * Mathf.PI * 2f) + 1f) / 2f; // 0 to 1
        float size = Mathf.Lerp(smallestSize, 1f, wave);

        Vector3 scale = startScale;
        if (changeX) scale.x *= size;
        if (changeY) scale.y *= size;
        if (changeZ) scale.z *= size;
        transform.localScale = scale;
    }
}
