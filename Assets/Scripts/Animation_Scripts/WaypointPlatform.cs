using UnityEngine;

// Follows a list of points
[RequireComponent(typeof(Rigidbody))]
public class WaypointPlatform : MonoBehaviour
{
    [Tooltip("Points measured from where you placed the platform. The first stop is always the starting position")]
    public Vector3[] points =
    {
        new Vector3(4f, 0f, 0f),
        new Vector3(4f, 0f, 4f),
        new Vector3(0f, 0f, 4f)
    };

    public float speed = 4f;

    [Tooltip("Seconds to wait at each point")]
    public float waitTime = 0.5f;

    [Tooltip("On = last point goes straight back to the start. Off = goes back the way it came")]
    public bool loop = true;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 currentPosition;
    private int targetIndex;   // 0 = start position, 1 = first point, 2 = second point...
    private int step = 1;      // 1 = forwards through the list, -1 = backwards
    private float waitTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by this script, not by gravity or hits
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        startPosition = transform.position;
        currentPosition = startPosition;
        targetIndex = points.Length > 0 ? 1 : 0;
    }

    void FixedUpdate()
    {
        if (points.Length == 0) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 target = GetPoint(targetIndex);
        currentPosition = Vector3.MoveTowards(currentPosition, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(currentPosition);

        if (currentPosition == target)
        {
            waitTimer = waitTime;
            ChooseNextPoint();
        }
    }

    Vector3 GetPoint(int index)
    {
        if (index == 0) return startPosition;
        return startPosition + points[index - 1];
    }

    void ChooseNextPoint()
    {
        int lastIndex = points.Length;

        if (loop)
        {
            targetIndex = targetIndex == lastIndex ? 0 : targetIndex + 1;
            return;
        }

        // Turn around at either end
        if (targetIndex == lastIndex) step = -1;
        else if (targetIndex == 0) step = 1;
        targetIndex += step;
    }
}
