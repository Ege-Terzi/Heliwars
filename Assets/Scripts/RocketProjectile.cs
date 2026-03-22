using UnityEngine;

public class RocketProjectile : MonoBehaviour
{
    [Header("Explosion")]
    public GameObject explosionPrefab; // Prefab spawned when the rocket collides
    public float destroyDelay = 0f; // Delay before destroying the rocket after impact

    [Header("Hit Reaction")]
    public float hitImpulse = 6f; // Force applied to hit reaction target

    [Header("Safety")]
    public float selfDestructAfter = 6f; // Start counting only after the rocket is fired

    private bool armed = false; // NEW: prevents collision/destruction logic before launch

    [Header("Orient To Velocity")]
    public bool orientToVelocity = true; // Rotate the rocket to face its movement direction
    public float rotateSpeed = 12f; // How quickly it aligns
    public Vector3 modelForwardAxis = Vector3.forward; // Which axis is the nose direction of the model

    // Cached components
    private Rigidbody rb; // Cached Rigidbody reference

    [Header("Explosion Sound")]
    public AudioClip explosionSound; // Sound played on explosion
    public float explosionVolume = 1f; // Volume of the explosion sound

    void FixedUpdate()
    {
        // Exit if orientation-to-velocity is disabled
        if (!orientToVelocity) return;

        // Cache Rigidbody if needed
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (rb == null) return; // Exit if no Rigidbody is found

        Vector3 v = rb.linearVelocity; // In some Unity versions, use rb.velocity instead
        if (v.sqrMagnitude < 0.001f) return; // Ignore very small movement

        // Face toward movement direction
        Quaternion desired = Quaternion.LookRotation(v.normalized, Vector3.up);

        // Correct orientation if the model's nose is not forward:
        // Example: if the model nose points to +X, rotate with FromToRotation
        Quaternion axisFix = Quaternion.FromToRotation(modelForwardAxis, Vector3.forward);
        desired = desired * Quaternion.Inverse(axisFix);

        // Smoothly rotate the rigidbody toward the desired direction
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, desired, rotateSpeed * Time.fixedDeltaTime));
    }

    // Called by RocketLauncher when firing
    public void Arm()
    {
        // Prevent arming more than once
        if (armed) return;

        // Mark the rocket as active/live
        armed = true;

        // Auto-destroy the rocket after a safety timeout
        Destroy(gameObject, selfDestructAfter);
    }

    void Play2DSound(AudioClip clip, float volume)
    {
        // Create a temporary GameObject to host the audio source
        GameObject tempGO = new GameObject("TempAudio");
        AudioSource aSource = tempGO.AddComponent<AudioSource>();

        // Configure and play the clip as 2D audio
        aSource.clip = clip;
        aSource.volume = volume;
        aSource.spatialBlend = 0f; // 2D sound
        aSource.Play();

        // Destroy the temporary object after playback finishes
        Destroy(tempGO, clip.length);
    }

    void OnCollisionEnter(Collision col)
    {
        // Ignore collisions while the rocket is still loaded/unarmed
        if (!armed) return;

        // Spawn explosion effect at contact point if available
        if (explosionPrefab != null)
        {
            Vector3 pos = col.contacts.Length > 0 ? col.contacts[0].point : transform.position;
            Instantiate(explosionPrefab, pos, Quaternion.identity);
        }

        // Play explosion sound if assigned
        if (explosionSound != null)
        {
            Play2DSound(explosionSound, explosionVolume);
        }

        // Try to find a HelicopterHitReaction on the collided object or its parents
        var hitReaction = col.collider.GetComponentInParent<HelicopterHitReaction>();
        if (hitReaction != null)
        {
            // Use contact point if available, otherwise use rocket position
            Vector3 hitPoint = col.contacts.Length > 0 ? col.contacts[0].point : transform.position;

            // Cache Rigidbody if needed to determine incoming direction
            if (rb == null) rb = GetComponent<Rigidbody>();

            Vector3 incomingDir = (rb != null && rb.linearVelocity.sqrMagnitude > 0.01f)
                ? rb.linearVelocity.normalized
                : transform.forward;

            // Apply physical hit reaction to the target
            hitReaction.ApplyHit(hitPoint, incomingDir, hitImpulse);

            // Try to find health component and apply rocket damage
            var health = col.collider.GetComponentInParent<HelicopterHealth>();
            if (health != null)
            {
                health.TakeDamage(40); // Rocket damage
            }
        }

        // Destroy the rocket after impact
        Destroy(gameObject, destroyDelay);
    }
}