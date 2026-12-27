using UnityEngine;

public class SlowDownPlatform : MonoBehaviour
{
    [Range(0.05f, 1f)]
    [Tooltip("Speed limit on this platform as a fraction of the ship's max speed (0.4 = 40%)")]
    public float speedLimitPercent = 0.4f;

    [Tooltip("How fast the ship loses speed while above the limit (units/sec per second)")]
    public float slowRate = 15f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<SpaceshipController>() == null) return;
        if (!IsOnTop(collision)) return;

        AudioManager.PlaySlowDown();
    }

    void OnCollisionStay(Collision collision)
    {
        SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        if (ship == null) return;
        if (!IsOnTop(collision)) return;

        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;

        float limit = ship.maxSpeed * speedLimitPercent;

        Vector3 v = rb.linearVelocity;
        Vector3 flat = new Vector3(v.x, 0f, v.z);
        if (flat.magnitude <= limit) return; // already slow enough, leave it alone

        float newSpeed = Mathf.MoveTowards(flat.magnitude, limit, slowRate * Time.fixedDeltaTime);
        flat = flat.normalized * newSpeed;

        rb.linearVelocity = new Vector3(flat.x, v.y, flat.z); // keep jump/gravity on Y
    }

    // True only if the ship is standing on the top surface
    bool IsOnTop(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
            if (contact.normal.y < -0.5f)
                return true;
        return false;
    }
}