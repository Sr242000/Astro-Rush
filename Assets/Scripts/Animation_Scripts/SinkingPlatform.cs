using UnityEngine;

// Sinks while the ship is on it, rises back when the ship leaves
[RequireComponent(typeof(Rigidbody))]
public class SinkingPlatform : MonoBehaviour
{
    [Tooltip("How far down it can sink")]
    public float sinkDistance = 4f;

    public float sinkSpeed = 1.5f;
    public float riseSpeed = 2f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private float currentDepth;
    private bool shipOnTop;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        float targetDepth = shipOnTop ? sinkDistance : 0f;
        float speed = shipOnTop ? sinkSpeed : riseSpeed;

        currentDepth = Mathf.MoveTowards(currentDepth, targetDepth, speed * Time.fixedDeltaTime);
        rb.MovePosition(startPosition + Vector3.down * currentDepth);
    }

    void OnCollisionEnter(Collision collision) { CheckShip(collision); }
    void OnCollisionStay(Collision collision) { CheckShip(collision); }

    void CheckShip(Collision collision)
    {
        if (collision.gameObject.GetComponent<SpaceshipController>() == null) return;
        if (IsOnTop(collision)) shipOnTop = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<SpaceshipController>() != null)
            shipOnTop = false;
    }

    // True only if the ship is standing on the top surface
    bool IsOnTop(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
            if (collision.GetContact(i).normal.y < -0.5f)
                return true;
        return false;
    }
}
