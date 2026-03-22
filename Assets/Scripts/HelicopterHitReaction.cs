using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HelicopterHitReaction : MonoBehaviour
{
    [Header("Knockback")]
    public float impulseMultiplier = 1.0f;   // Scale the hit force up/down
    public float torqueMultiplier = 0.3f;    // Add a small amount of rotation

    [Header("Visual Shake")]
    public Transform visualToShake;          // Assign Helicopter_Visual here
    public float shakeDuration = 0.18f;      // How long the visual shake lasts
    public float shakeMagnitude = 0.12f;     // How strong the visual shake is

    Rigidbody rb; // Cached Rigidbody reference
    Coroutine shakeCo; // Reference to the currently running shake coroutine
    Vector3 visualStartLocalPos; // Original local position of the visual object before shaking

    void Awake()
    {
        // Cache the Rigidbody component
        rb = GetComponent<Rigidbody>();

        // Store the initial local position of the visual object
        if (visualToShake != null)
            visualStartLocalPos = visualToShake.localPosition;
    }

    public void ApplyHit(Vector3 hitPoint, Vector3 incomingDirection, float impulse)
    {
        // Physical stagger/knockback
        Vector3 force = incomingDirection.normalized * (impulse * impulseMultiplier);
        rb.AddForceAtPosition(force, hitPoint, ForceMode.Impulse);

        // Add a bit of rotation as well (nice shake effect)
        rb.AddTorque(Vector3.forward * (force.x * torqueMultiplier), ForceMode.Impulse);

        // Visual shake
        if (visualToShake != null)
        {
            // Stop previous shake if one is already running
            if (shakeCo != null) StopCoroutine(shakeCo);

            // Start a new shake routine
            shakeCo = StartCoroutine(ShakeRoutine());
        }
    }

    IEnumerator ShakeRoutine()
    {
        float t = 0f; // Elapsed shake time
        visualStartLocalPos = visualToShake.localPosition; // Refresh base position before shaking

        while (t < shakeDuration)
        {
            // Advance time
            t += Time.deltaTime;

            // Generate random shake offset
            Vector3 rnd = Random.insideUnitSphere * shakeMagnitude;

            // In 2.5D, keep Z fixed if desired
            rnd.z = 0f;

            // Apply shake offset
            visualToShake.localPosition = visualStartLocalPos + rnd;

            yield return null;
        }

        // Restore original visual position after shake ends
        visualToShake.localPosition = visualStartLocalPos;
        shakeCo = null; // Clear coroutine reference
    }

    // Public inquiry for other systems to know whether the helicopter is
    // currently in the short hit-shake routine.
    public bool IsShaking => shakeCo != null;
}