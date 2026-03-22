using UnityEngine;

// Automatically destroys this GameObject
// after its ParticleSystem has finished playing.
public class AutoDestroyParticle : MonoBehaviour
{
    void Start()
    {
        // Try to get the ParticleSystem component on this object.
        var ps = GetComponent<ParticleSystem>();

        // If a ParticleSystem exists, destroy the object after
        // its duration + maximum start lifetime + a small buffer.
        if (ps != null)
            Destroy(gameObject, ps.main.duration + ps.main.startLifetime.constantMax + 0.2f);
        else
            // If no ParticleSystem exists, destroy it after 2 seconds as a fallback.
            Destroy(gameObject, 2f);
    }
}