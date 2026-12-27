using UnityEngine;

// Rocks from side to side like a seesaw
[RequireComponent(typeof(Rigidbody))]
public class TiltingPlatform : MonoBehaviour
{
    [Tooltip("(0,0,1) = tilts left/right, (1,0,0) = tilts forward/back")]
    public Vector3 tiltAxis = Vector3.forward;

    [Tooltip("Biggest tilt in degrees")]
    [Range(0f, 45f)] public float maxAngle = 15f;

    [Tooltip("Seconds for one full rock there and back")]
    [Min(0.1f)] public float cycleTime = 4f;

    [Range(0f, 1f)] public float startOffset = 0f;

    private Rigidbody rb;
    private Quaternion startRotation;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        float angle = Mathf.Sin((timer / cycleTime + startOffset) * Mathf.PI * 2f) * maxAngle;
        rb.MoveRotation(Quaternion.AngleAxis(angle, tiltAxis) * startRotation);
    }
}
