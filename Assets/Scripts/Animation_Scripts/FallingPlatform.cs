using System.Collections;
using UnityEngine;

// Shakes after the ship lands on it, then falls
[RequireComponent(typeof(Rigidbody))]
public class FallingPlatform : MonoBehaviour
{
    [Tooltip("Seconds it shakes before falling")]
    public float shakeTime = 0.6f;

    [Tooltip("How far it shakes sideways")]
    public float shakeAmount = 0.05f;

    [Tooltip("How quickly it speeds up while falling")]
    public float fallAcceleration = 15f;

    [Tooltip("Disappears after falling this far. Keep it above the DeadZonePlane")]
    public float fallDistance = 8f;

    private Rigidbody rb;
    private bool triggered;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnCollisionEnter(Collision collision) { TryTrigger(collision); }

    // Also checked here in case the ship touched the side first, then slid on top
    void OnCollisionStay(Collision collision) { TryTrigger(collision); }

    void TryTrigger(Collision collision)
    {
        if (triggered) return;
        if (collision.gameObject.GetComponent<SpaceshipController>() == null) return;
        if (!IsOnTop(collision)) return;

        triggered = true;
        StartCoroutine(FallRoutine());
    }

    IEnumerator FallRoutine()
    {
        Vector3 startPosition = transform.position;

        // 1) Shake as a warning
        for (float t = 0f; t < shakeTime; t += Time.fixedDeltaTime)
        {
            float shake = Mathf.Sin(t * 60f) * shakeAmount;
            rb.MovePosition(startPosition + Vector3.right * shake);
            yield return new WaitForFixedUpdate();
        }

        // 2) Fall, getting faster
        float speed = 0f;
        float fallen = 0f;
        while (fallen < fallDistance)
        {
            speed += fallAcceleration * Time.fixedDeltaTime;
            fallen += speed * Time.fixedDeltaTime;
            rb.MovePosition(startPosition + Vector3.down * fallen);
            yield return new WaitForFixedUpdate();
        }

        // 3) Gone. Restarting the level brings it back
        gameObject.SetActive(false);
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
