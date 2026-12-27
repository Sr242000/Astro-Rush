using UnityEngine;

// Travels in a circle while staying flat. The circle is centred on where you place it
[RequireComponent(typeof(Rigidbody))]
public class CircularPlatform : MonoBehaviour
{
    public float radius = 3f;

    [Tooltip("Seconds for one full circle")]
    [Min(0.1f)] public float cycleTime = 5f;

    [Tooltip("Off = circles flat along the track. On = circles up and down like a Ferris wheel")]
    public bool vertical = false;

    public bool clockwise = true;

    [Range(0f, 1f)] public float startOffset = 0f;

    private Rigidbody rb;
    private Vector3 center;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        center = transform.position;
        transform.position = GetPosition(); // begin on the circle, not in the middle
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        rb.MovePosition(GetPosition());
    }

    Vector3 GetPosition()
    {
        float angle = (timer / cycleTime + startOffset) * Mathf.PI * 2f;
        if (clockwise) angle = -angle;

        float a = Mathf.Cos(angle) * radius;
        float b = Mathf.Sin(angle) * radius;

        return center + (vertical ? new Vector3(a, b, 0f) : new Vector3(a, 0f, b));
    }
}
