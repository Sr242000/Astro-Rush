using System.Collections;
using UnityEngine;

// Slides out, waits, slides back in, waits
[RequireComponent(typeof(Rigidbody))]
public class RetractingPlatform : MonoBehaviour
{
    [Tooltip("Where it hides, measured from where you placed it. (10,0,0) = 10 units to the right")]
    public Vector3 hiddenOffset = new Vector3(10f, 0f, 0f);

    public float moveSpeed = 6f;

    [Tooltip("Seconds it stays out (safe to land on)")]
    public float timeOut = 2f;

    [Tooltip("Seconds it stays hidden")]
    public float timeHidden = 1f;

    public bool startHidden = false;

    private Rigidbody rb;
    private Vector3 outPosition;
    private Vector3 hiddenPosition;
    private Vector3 currentPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        outPosition = transform.position;
        hiddenPosition = outPosition + hiddenOffset;
        currentPosition = startHidden ? hiddenPosition : outPosition;
        transform.position = currentPosition;
    }

    IEnumerator Start()
    {
        bool isHidden = startHidden;

        while (true)
        {
            yield return new WaitForSeconds(isHidden ? timeHidden : timeOut);

            Vector3 target = isHidden ? outPosition : hiddenPosition;
            while (currentPosition != target)
            {
                currentPosition = Vector3.MoveTowards(currentPosition, target, moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(currentPosition);
                yield return new WaitForFixedUpdate();
            }

            isHidden = !isHidden;
        }
    }
}
