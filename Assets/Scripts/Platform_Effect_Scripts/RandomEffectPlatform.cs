using UnityEngine;

public class RandomEffectPlatform : MonoBehaviour
{
    private enum Effect { SpeedBoost, Crash, SlowDown, Slippery, Normal }

    [Header("Random Settings")]
    [Tooltip("Seconds before the hidden effect is picked again")]
    public float changeInterval = 2f;

    [Header("Odds (bigger number = more likely)")]
    public int speedBoostWeight = 20;
    public int crashWeight = 30;
    public int slowDownWeight = 25;
    public int slipperyWeight = 25;
    public int normalWeight = 5; // rare: platform does nothing

    [Header("Debug (watch this in Play mode)")]
    [SerializeField] private Effect currentEffect;

    [Header("Speed Boost")]
    public float boostedSpeed = 35f;

    [Header("Slow Down")]
    [Range(0.05f, 1f)]
    public float speedLimitPercent = 0.4f;
    public float slowRate = 15f;

    [Header("Slippery")]
    public float slipForce = 40f;
    public float wobbleFrequency = 1.5f;
    [Range(0f, 1f)]
    public float randomness = 0.05f;

    private float timer;
    private bool shipOnPlatform;

    void Start()
    {
        PickRandomEffect();
    }

    void Update()
    {
        if (shipOnPlatform) return; // effect is locked while the ship is here

        timer += Time.deltaTime;
        if (timer >= changeInterval)
            PickRandomEffect();
    }

    void PickRandomEffect()
    {
        timer = 0f;

        int total = speedBoostWeight + crashWeight + slowDownWeight + slipperyWeight + normalWeight;
        if (total <= 0)
        {
            Debug.LogWarning("RandomEffectPlatform: all weights are 0", this);
            currentEffect = Effect.SpeedBoost;
            return;
        }

        // Roll a number from 0 to total-1, then see which slice it lands in
        int roll = Random.Range(0, total);

        if (roll < speedBoostWeight) { currentEffect = Effect.SpeedBoost; return; }
        roll -= speedBoostWeight;

        if (roll < crashWeight) { currentEffect = Effect.Crash; return; }
        roll -= crashWeight;

        if (roll < slowDownWeight) { currentEffect = Effect.SlowDown; return; }
        roll -= slowDownWeight;

        if (roll < slipperyWeight) { currentEffect = Effect.Slippery; return; }

        currentEffect = Effect.Normal;
    }

    void OnCollisionEnter(Collision collision)
    {
        TryLand(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        // Also checked here in case the ship touched the side first, then slid on top
        TryLand(collision);
        if (!shipOnPlatform) return;

        SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        Rigidbody rb = collision.rigidbody;
        if (ship == null || rb == null || ship.IsFinished) return;

        switch (currentEffect)
        {
            case Effect.SpeedBoost: ApplyBoost(rb); break;
            case Effect.SlowDown: ApplySlowDown(rb, ship); break;
            case Effect.Slippery: ApplySlippery(rb); break;
                // Crash happens once, in StartEffect(). Normal does nothing.
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<SpaceshipController>() == null) return;
        LeavePlatform();
    }

    void OnDisable()
    {
        LeavePlatform(); // safety: scene change / platform disabled
    }

    void TryLand(Collision collision)
    {
        if (shipOnPlatform) return;

        SpaceshipController ship = collision.gameObject.GetComponent<SpaceshipController>();
        if (ship == null || ship.IsFinished) return;
        if (!IsOnTop(collision)) return;

        shipOnPlatform = true;
        StartEffect();
    }

    // Runs once per landing
    void StartEffect()
    {
        Debug.Log("Random platform effect: " + currentEffect, this);

        if (UIManager.Instance != null)
            UIManager.Instance.ShowEffectMessage(GetEffectName(currentEffect));

        switch (currentEffect)
        {
            case Effect.SpeedBoost:
                AudioManager.PlaySpeedBoost();
                break;
            case Effect.SlowDown:
                AudioManager.PlaySlowDown();
                break;
            case Effect.Slippery:
                AudioManager.StartSlippery();
                break;
            case Effect.Crash:
                if (GameManager.Instance != null)
                    GameManager.Instance.EndGame(); // plays the crash sound + explosion
                break;
        }
    }

    string GetEffectName(Effect effect)
    {
        switch (effect)
        {
            case Effect.SpeedBoost: return "Speed Boost";
            case Effect.Crash: return "Crash";
            case Effect.SlowDown: return "Slowdown";
            case Effect.Slippery: return "Slippery";
            default: return "No Effect";
        }
    }

    void LeavePlatform()
    {
        if (!shipOnPlatform) return;

        if (currentEffect == Effect.Slippery)
            AudioManager.StopSlippery();

        shipOnPlatform = false;
        timer = 0f;
    }

    void ApplyBoost(Rigidbody rb)
    {
        Vector3 v = rb.linearVelocity;
        v.z = boostedSpeed;
        rb.linearVelocity = v;
    }

    void ApplySlowDown(Rigidbody rb, SpaceshipController ship)
    {
        float limit = ship.maxSpeed * speedLimitPercent;

        Vector3 v = rb.linearVelocity;
        Vector3 flat = new Vector3(v.x, 0f, v.z);
        if (flat.magnitude <= limit) return;

        float newSpeed = Mathf.MoveTowards(flat.magnitude, limit, slowRate * Time.fixedDeltaTime);
        flat = flat.normalized * newSpeed;
        rb.linearVelocity = new Vector3(flat.x, v.y, flat.z);
    }

    void ApplySlippery(Rigidbody rb)
    {
        if (rb.linearVelocity.sqrMagnitude <= 0.1f) return;

        Vector3 side = Vector3.Cross(Vector3.up, rb.linearVelocity).normalized;
        float wave = Mathf.Sin(Time.time * wobbleFrequency * Mathf.PI * 2f);

        Vector3 slip = side * wave + Random.insideUnitSphere * randomness;
        slip.y = 0f;

        rb.AddForce(slip.normalized * slipForce * Time.fixedDeltaTime, ForceMode.Impulse);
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