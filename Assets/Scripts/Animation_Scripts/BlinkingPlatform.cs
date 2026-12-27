using System.Collections;
using UnityEngine;

// Disappears and comes back on a timer, flashing first as a warning
public class BlinkingPlatform : MonoBehaviour
{
    [Tooltip("Seconds it is solid, not counting the warning")]
    public float visibleTime = 2f;

    [Tooltip("Seconds it flashes before disappearing (still solid)")]
    public float warningTime = 0.8f;

    [Tooltip("Seconds it is gone")]
    public float hiddenTime = 1.5f;

    [Tooltip("Extra wait before the first cycle, so platforms don't all vanish together")]
    public float startDelay = 0f;

    private const float FlashInterval = 0.1f;

    private Renderer[] renderers;
    private Collider[] colliders;
    private Rigidbody shipRb;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

    IEnumerator Start()
    {
        SpaceshipController ship = FindAnyObjectByType<SpaceshipController>();
        if (ship != null) shipRb = ship.GetComponent<Rigidbody>();

        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            yield return new WaitForSeconds(visibleTime);

            // Flash as a warning
            bool show = false;
            for (float t = 0f; t < warningTime; t += FlashInterval)
            {
                SetVisible(show);
                show = !show;
                yield return new WaitForSeconds(FlashInterval);
            }

            // Gone
            SetVisible(false);
            SetSolid(false);
            if (shipRb != null) shipRb.WakeUp(); // a parked ship must notice the floor is gone
            yield return new WaitForSeconds(hiddenTime);

            // Back again
            SetVisible(true);
            SetSolid(true);
        }
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers) r.enabled = visible;
    }

    void SetSolid(bool solid)
    {
        foreach (Collider c in colliders) c.enabled = solid;
    }
}
