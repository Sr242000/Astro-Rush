using UnityEngine;

// Turns flat like a turntable
[RequireComponent(typeof(Rigidbody))]
public class SpinningPlatform : MonoBehaviour
{
    [Tooltip("Degrees per second. Negative = other direction")]
    public float spinSpeed = 45f;

    private Rigidbody rb;
    private Quaternion startRotation;
    private float angle;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        angle = Mathf.Repeat(angle + spinSpeed * Time.fixedDeltaTime, 360f);
        rb.MoveRotation(Quaternion.AngleAxis(angle, Vector3.up) * startRotation);
    }
}
