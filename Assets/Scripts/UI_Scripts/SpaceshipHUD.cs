using UnityEngine;
using TMPro;

public class SpaceshipHUD : MonoBehaviour
{
    [Header("References")]
    public Rigidbody spaceshipRigidbody;
    public Transform levelEndPoint;

    [Header("UI Text")]
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI progressText;

    [Header("Speed Display")]
    [Tooltip("1 = raw Unity units/sec. 3.6 = km/h look. Purely cosmetic.")]
    public float speedMultiplier = 3.6f;

    private Vector3 startPosition;
    private Vector3 trackDirection;   // start -> end (flattened)
    private float totalDistance;

    void Start()
    {
        startPosition = spaceshipRigidbody.position;

        // Ignore height differences so jumping doesn't affect progress
        Vector3 toEnd = levelEndPoint.position - startPosition;
        toEnd.y = 0f;

        totalDistance = toEnd.magnitude;
        trackDirection = toEnd.normalized;
    }

    void Update()
    {
        UpdateSpeedUI();
        UpdateProgressUI();
    }

    void UpdateSpeedUI()
    {
        Vector3 v = spaceshipRigidbody.linearVelocity;
        v.y = 0f;
        float metersPerSecond = v.magnitude;

        if (GameSettings.UseMph)
            speedText.text = $"Speed: {metersPerSecond * 2.23694f:F0} mph";
        else
            speedText.text = $"Speed: {metersPerSecond * speedMultiplier:F0} km/h";
    }

    void UpdateProgressUI()
    {
        if (totalDistance < 0.01f) return;

        // How far the ship has travelled along the start -> end line
        Vector3 offset = spaceshipRigidbody.position - startPosition;
        offset.y = 0f;
        float travelled = Vector3.Dot(offset, trackDirection);

        float percent = Mathf.Clamp01(travelled / totalDistance) * 100f;
        progressText.text = $"Progress: {percent:F0}%";
    }
}