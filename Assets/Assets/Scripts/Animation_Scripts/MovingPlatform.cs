using UnityEngine;

// Horizontal, vertical, forward/backward, diagonal and gentle hover
[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("(1,0,0) = left/right, (0,1,0) = up/down, (0,0,1) = forward/back")]
    public Vector3 moveDirection = Vector3.right;

    [Tooltip("How far it moves to each side of its starting position")]
    public float distance = 3f;

    [Tooltip("Seconds for one full trip there and back")]
    [Min(0.1f)] public float cycleTime = 4f;

    [Tooltip("Where in the cycle it starts. 0.5 = moves opposite to a platform set to 0")]
    [Range(0f, 1f)] public float startOffset = 0f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        // Sin goes smoothly between -1 and 1, so the platform slows at each end
        float wave = Mathf.Sin((timer / cycleTime + startOffset) * Mathf.PI * 2f);
        rb.MovePosition(startPosition + moveDirection.normalized * distance * wave);
    }
}
