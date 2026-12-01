using UnityEngine;

public abstract class SliceableObject : MonoBehaviour
{
    [Tooltip("Effet plus détaillé utilisé dans le build Windows PCVR.")]
    public GameObject sliceEffectPCVR;
    [Tooltip("Effet allégé utilisé dans le build Android/Quest.")]
    public GameObject sliceEffectQuest;
    public AudioClip sliceAudioClip;

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("fruitKillZone"))
        {
            OnMissed();
            Destroy(gameObject);
        }
    }

    // Méthodes virtuelles à override
    protected virtual void OnMissed() { }
    public virtual void IsSliced() { }

    public virtual void IsSliced(Vector3 hitPoint)
    {
        SpawnSliceEffect(hitPoint);
        IsSliced();
    }

    protected void SpawnSliceEffect(Vector3 hitPoint)
    {
        GameObject effect;

        if (Application.platform == RuntimePlatform.Android)
        {
            effect = sliceEffectQuest;
        }
        else
        {
            effect = sliceEffectPCVR;
        }

        if (effect == null)
            return;

        GameObject instance = Instantiate(effect, hitPoint, Quaternion.identity);
        ParticleSystem[] systems = instance.GetComponentsInChildren<ParticleSystem>(true);
        float lifetime = 0f;

        foreach (ParticleSystem system in systems)
        {
            var main = system.main;
            lifetime = Mathf.Max(lifetime, main.duration + main.startLifetime.constantMax);

            if (Application.platform != RuntimePlatform.Android)
                continue;

            main.maxParticles = Mathf.Min(main.maxParticles, 16);
            main.startLifetimeMultiplier *= 0.65f;

            var emission = system.emission;
            emission.rateOverTimeMultiplier = 0f;
            emission.rateOverDistanceMultiplier = 0f;
            ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[emission.burstCount];
            int burstCount = emission.GetBursts(bursts);
            for (int i = 0; i < burstCount; i++)
            {
                float originalCount = bursts[i].count.constantMax;
                bursts[i].count = Mathf.Max(1f, originalCount / 3f);
            }
            emission.SetBursts(bursts, burstCount);

            var collision = system.collision;
            collision.enabled = false;
            var trails = system.trails;
            trails.enabled = false;
        }

        foreach (ParticleSystem system in systems)
        {
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Play(false);
        }

        Destroy(instance, Mathf.Max(2f, lifetime + 0.5f));
    }
}
