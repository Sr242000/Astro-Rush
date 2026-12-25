using System.Collections;
using UnityEngine;

// Pops up and throws the ship into the air
[RequireComponent(typeof(Rigidbody))]
public class LaunchPlatform : MonoBehaviour
{
    [Tooltip("Upward speed given to the ship")]
    public float launchSpeed = 10f;

    [Header("Platform pop (visual)")]
    public float popHeight = 0.4f;

    [Tooltip("Keep this lower than Launch Speed")]
    public float popSpeed = 4f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private bool launching;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPosition = transform.position;
    }

    void OnCollisionEnter(Collision collision) { TryLaunch(collision); }
    void OnCollisionStay(Collision collision) { TryLaunch(collision); }

    void TryLaunch(Collision collision)
    {
        if (launching) return;

        SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        if (ship == null || ship.IsFinished) return;
        if (!IsOnTop(collision)) return;

        Rigidbody shipRb = collision.rigidbody;
        if (shipRb == null) return;

        // Replace only the upward speed, keep forward and sideways speed
        Vector3 v = shipRb.linearVelocity;
        v.y = launchSpeed;
        shipRb.linearVelocity = v;

        launching = true;
        StartCoroutine(PopRoutine());
    }

    IEnumerator PopRoutine()
    {
        yield return MoveToHeight(0f, popHeight);
        yield return MoveToHeight(popHeight, 0f);
        launching = false;
    }

    IEnumerator MoveToHeight(float from, float to)
    {
        float height = from;
        while (height != to)
        {
            height = Mathf.MoveTowards(height, to, popSpeed * Time.fixedDeltaTime);
            rb.MovePosition(startPosition + Vector3.up * height);
            yield return new WaitForFixedUpdate();
        }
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
