using UnityEngine;

public class ParticleActivator : MonoBehaviour
{
    [Tooltip("Leave empty to auto-use every ParticleSystem on this object and its children")]
    public ParticleSystem[] flames;

    [Header("Flame at full speed")]
    public float maxEmissionRate = 80f;
    public float maxSizeMultiplier = 1f;

    [Header("Behaviour")]
    [Range(0f, 0.2f)] public float idleThreshold = 0.03f; // below this = flames fully off
    public float smoothing = 6f;                          // higher = reacts faster

    private float current;
    private float[] baseSize;

    void Awake()
    {
        if (flames == null || flames.Length == 0)
            flames = GetComponentsInChildren<ParticleSystem>();

        baseSize = new float[flames.Length];
        for (int i = 0; i < flames.Length; i++)
            baseSize[i] = flames[i].main.startSizeMultiplier;
    }

    // intensity: 0 = idle, 1 = full speed
    public void SetIntensity(float intensity)
    {
        current = Mathf.Lerp(current, Mathf.Clamp01(intensity), smoothing * Time.deltaTime);

        for (int i = 0; i < flames.Length; i++)
        {
            var ps = flames[i];

            if (current < idleThreshold)
            {
                if (ps.isPlaying) ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                continue;
            }

            if (!ps.isPlaying) ps.Play();

            var emission = ps.emission;
            emission.rateOverTime = current * maxEmissionRate;

            var main = ps.main;
            main.startSizeMultiplier = baseSize[i] * Mathf.Lerp(0.4f, maxSizeMultiplier, current);
        }
    }

    // kept so nothing else breaks
    public void ActivateParticles() { SetIntensity(1f); }
    public void DeactivateParticles() { SetIntensity(0f); }
}