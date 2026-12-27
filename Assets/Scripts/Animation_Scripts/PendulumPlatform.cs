using UnityEngine;

// Swings left and right as if hanging from a point above it
[RequireComponent(typeof(Rigidbody))]
public class PendulumPlatform : MonoBehaviour
{
    [Tooltip("Height of the invisible hanging point above the platform")]
    public float ropeLength = 8f;

    [Tooltip("Biggest swing in degrees")]
    [Range(0f, 80f)] public float maxAngle = 30f;

    [Tooltip("Seconds for one full swing there and back")]
    [Min(0.1f)] public float cycleTime = 4f;

    [Range(0f, 1f)] public float startOffset = 0f;

    private Rigidbody rb;
    private Vector3 pivot;
    private Quaternion startRotation;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        pivot = transform.position + Vector3.up * ropeLength;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        float angle = Mathf.Sin((timer / cycleTime + startOffset) * Mathf.PI * 2f) * maxAngle;
        Quaternion swing = Quaternion.AngleAxis(angle, Vector3.forward);

        rb.MovePosition(pivot + swing * Vector3.down * ropeLength);
        rb.MoveRotation(swing * startRotation);
    }
}
