using System.Collections;
using UnityEngine;

// Stays still, then flips over, again and again
[RequireComponent(typeof(Rigidbody))]
public class FlippingPlatform : MonoBehaviour
{
    [Tooltip("Seconds it stays flat between flips")]
    public float waitTime = 2.5f;

    [Tooltip("Seconds one flip takes")]
    [Min(0.1f)] public float flipTime = 0.8f;

    [Tooltip("Extra wait before the first flip, so platforms don't all flip together")]
    public float startDelay = 0f;

    private Rigidbody rb;
    private Quaternion startRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startRotation = transform.rotation;
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(startDelay);

        float angle = 0f;
        while (true)
        {
            yield return new WaitForSeconds(waitTime);

            float targetAngle = angle + 180f;
            while (angle < targetAngle)
            {
                yield return new WaitForFixedUpdate();
                angle = Mathf.MoveTowards(angle, targetAngle, 180f / flipTime * Time.fixedDeltaTime);
                rb.MoveRotation(Quaternion.AngleAxis(angle, Vector3.forward) * startRotation);
            }

            if (angle >= 360f) angle = 0f; // same rotation, keeps the number small
        }
    }
}
