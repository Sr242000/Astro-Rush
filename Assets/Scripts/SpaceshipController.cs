using UnityEngine;
using System.Collections;

public class SpaceshipController : MonoBehaviour
{
    public float acceleration = 10f;
    public float deceleration = 5f;
    public float maxSpeed = 20f;          // normal top speed with W (m/s). HUD km/h = this x 3.6
    public float turnSpeed = 10f;
    public float jumpForce = 8f;
    public ParticleActivator rocketFlame;

    [Header("Speed Limits")]
    public float topSpeed = 100f;         // absolute ceiling, only reached on boost platforms (100 m/s = 360 km/h)
    public float overSpeedSlowdown = 2f;  // how fast extra boost speed fades back to maxSpeed (higher = faster)

    [Header("Crash Settings")]
    public float crashImpactSpeed = 12f;   // impact speed into a wall/obstacle that causes game over (landings are ignored)

    [Header("Finish Settings")]
    public float finishBrakeStrength = 3f;   // higher = stops faster
    public float finishStopThreshold = 0.5f; // speed at which we call it "stopped"
    public float finishTimeout = 4f;         // safety: show UI after this many seconds anyway

    [Header("Audio")]
    public float minLandSoundSpeed = 1.5f; // ignore tiny touches / rolling contact

    [Header("Explosion")]
    public GameObject explosionPrefab;
    private bool isDead;

    private Rigidbody rb;
    private bool isGrounded = false;
    private bool canDoubleJump = false;
    private bool isFinished = false;

    // Input is read in Update and used in FixedUpdate
    private bool accelerateHeld;
    private bool brakeHeld;
    private bool leftHeld;
    private bool rightHeld;

    public bool IsFinished => isFinished;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        UpdateFlames();
        if (isFinished) return; // controls locked

        // Read keys every frame (never miss a press)...
        accelerateHeld = Input.GetKey(KeyCode.W);
        brakeHeld = Input.GetKey(KeyCode.S);
        leftHeld = Input.GetKey(KeyCode.A);
        rightHeld = Input.GetKey(KeyCode.D);

        HandleJump();
    }

    void FixedUpdate()
    {
        // ...but apply physics forces at the fixed physics rate
        if (isFinished) return;

        MoveForwardBackward();
        MoveLeftRight();
        LimitSpeed();
    }

    // Called by FinishPlatform
    public void StartFinishSequence()
    {
        if (isFinished) return;
        isFinished = true;
        StartCoroutine(FinishRoutine());
    }

    IEnumerator FinishRoutine()
    {
        float timer = 0f;

        while (timer < finishTimeout && rb.linearVelocity.magnitude > finishStopThreshold)
        {
            // Smoothly bleed off horizontal velocity (keep gravity on Y)
            Vector3 v = rb.linearVelocity;
            Vector3 flat = new Vector3(v.x, 0f, v.z);
            flat = Vector3.Lerp(flat, Vector3.zero, finishBrakeStrength * Time.deltaTime);
            rb.linearVelocity = new Vector3(flat.x, v.y, flat.z);

            timer += Time.deltaTime;
            yield return null;
        }

        // Fully stop horizontal motion, then show the UI
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        GameManager.Instance.CompleteLevel();
    }

    void MoveForwardBackward()
    {
        float forwardSpeed = rb.linearVelocity.z;

        // W only adds speed up to the normal maxSpeed
        if (accelerateHeld && forwardSpeed < maxSpeed)
            rb.AddForce(Vector3.forward * acceleration, ForceMode.Acceleration);

        // S only brakes while moving forward (no reversing)
        if (brakeHeld && forwardSpeed > 0.1f)
            rb.AddForce(-Vector3.forward * deceleration, ForceMode.Acceleration);
    }

    void MoveLeftRight()
    {
        if (leftHeld)
            rb.AddForce(Vector3.left * turnSpeed, ForceMode.Acceleration);
        else if (rightHeld)
            rb.AddForce(Vector3.right * turnSpeed, ForceMode.Acceleration);
    }

    void LimitSpeed()
    {
        Vector3 v = rb.linearVelocity;

        // Above normal max (e.g. just left a boost platform): fade back down to maxSpeed.
        // While on a boost platform, the platform re-applies its speed every physics step, so the boost holds.
        if (v.z > maxSpeed)
            v.z = Mathf.Lerp(v.z, maxSpeed, overSpeedSlowdown * Time.fixedDeltaTime);

        // Never go above the absolute ceiling
        v.z = Mathf.Min(v.z, topSpeed);

        rb.linearVelocity = v;
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isGrounded = false;
                canDoubleJump = true;
                AudioManager.PlayJump();
            }
            else if (canDoubleJump)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                canDoubleJump = false;
                AudioManager.PlayDoubleJump();
            }
        }
    }

    void UpdateFlames()
    {
        if (isDead)
        {
            if (rocketFlame != null) rocketFlame.SetIntensity(0f);
            AudioManager.SetEngine(0f);
            return;
        }

        Vector3 v = rb.linearVelocity;
        float flatSpeed = new Vector3(v.x, 0f, v.z).magnitude;
        float speed01 = flatSpeed / maxSpeed;

        if (rocketFlame != null) rocketFlame.SetIntensity(speed01);

        // Engine plays while moving OR while holding accelerate
        bool accelerating = !isFinished && Input.GetKey(KeyCode.W);
        AudioManager.SetEngine(accelerating ? Mathf.Max(speed01, 0.3f) : speed01);
    }

    void OnCollisionEnter(Collision collision)
    {
        bool landedOnGround = false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                isGrounded = true;
                landedOnGround = true;
                break;
            }
        }

        // A crash replaces the landing sound
        if (CheckHighSpeedCrash(collision)) return;

        if (landedOnGround) PlayLandingSound(collision);
    }

    bool CheckHighSpeedCrash(Collision collision)
    {
        if (isFinished) return false;
        if (collision.gameObject.GetComponent<FinishPlatform>() != null) return false;

        foreach (ContactPoint contact in collision.contacts)
        {
            // The surface faces upward, so this is a landing, not a crash
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f) continue;

            // Wall, front edge or obstacle: how fast did we hit it?
            float impactSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, contact.normal));

            if (impactSpeed >= crashImpactSpeed)
            {
                // Temporary: shows what caused the crash. Delete when you finish testing.
                Debug.Log($"Crashed into {collision.gameObject.name} | impact {impactSpeed:F1} | normal {contact.normal}", collision.gameObject);

                GameManager.Instance.EndGame(); // plays the crash sound
                return true;
            }
        }
        return false;
    }

    void PlayLandingSound(Collision collision)
    {
        GameObject other = collision.gameObject;

        // These platforms handle their own sounds
        if (other.GetComponent<CrashPlatform>() != null) return;
        if (other.GetComponent<SlipperyPlatform>() != null) return;
        if (other.GetComponent<SpeedBoostPlatform>() != null) return;
        if (other.GetComponent<SlowDownPlatform>() != null) return;

        float impactSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, collision.GetContact(0).normal));
        if (impactSpeed < minLandSoundSpeed) return;

        AudioManager.PlayLand();
    }

    public void Explode()
    {
        if (isDead) return;
        isDead = true;
        AudioManager.StopSlippery();
        isFinished = true; // locks controls and disables the high-speed crash check

        // Stop the ship where it is
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        // Hide the ship (this also hides the flame particles) and stop further collisions
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;

        // Spawn the explosion
        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 5f); // safety cleanup
        }
    }
}