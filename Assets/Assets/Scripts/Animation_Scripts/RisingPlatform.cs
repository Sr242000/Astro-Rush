using UnityEngine;

// Waits below the track and rises into place when the ship gets close
[RequireComponent(typeof(Rigidbody))]
public class RisingPlatform : MonoBehaviour
{
    [Tooltip("How far below its placed position it starts")]
    public float riseHeight = 8f;

    public float riseSpeed = 12f;

    [Tooltip("Starts rising when the ship is this far away along the track")]
    public float triggerDistance = 40f;

    private Rigidbody rb;
    private Vector3 finalPosition;
    private Vector3 currentPosition;
    private Transform ship;
    private bool rising;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        // Place it where it should END UP. It moves itself down when the level starts
        finalPosition = transform.position;
        currentPosition = finalPosition + Vector3.down * riseHeight;
        transform.position = currentPosition;
    }

    void Start()
    {
        SpaceshipController controller = FindAnyObjectByType<SpaceshipController>();
        if (controller != null) ship = controller.transform;
    }

    void FixedUpdate()
    {
        if (ship == null) return;

        // The ship travels along +Z
        if (!rising && finalPosition.z - ship.position.z <= triggerDistance)
            rising = true;

        if (!rising || currentPosition == finalPosition) return;

        currentPosition = Vector3.MoveTowards(currentPosition, finalPosition, riseSpeed * Time.fixedDeltaTime);
        rb.MovePosition(currentPosition);
    }
}
