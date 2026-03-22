using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RotorDamageDealer : MonoBehaviour
{
    public float damagePerSpeedUnit = 1.0f; // Damage multiplier based on impact speed
    public float minImpactSpeed = 0.5f; // Minimum relative impact speed required to deal damage
    public float cooldown = 0.1f; // Minimum time between consecutive damage applications

    [Header("Attacker")]
    public HelicopterIdentity attackerIdentity; // Will be assigned automatically

    float lastHitTime; // Tracks the last time damage was dealt

    Vector3 prevPos; // Previous frame position of the rotor tip
    Vector3 tipVelocity; // Calculated world-space velocity of the rotor tip

    void Awake()
    {
        // Initialize previous position for tip velocity calculation
        prevPos = transform.position;

        // Auto-find the helicopter identity from parent if not assigned manually
        if (attackerIdentity == null)
            attackerIdentity = GetComponentInParent<HelicopterIdentity>();
    }

    void FixedUpdate()
    {
        // Calculate rotor tip velocity based on movement between physics frames
        var p = transform.position;
        tipVelocity = (p - prevPos) / Time.fixedDeltaTime;
        prevPos = p;
    }

    // Try to deal damage when a collision starts
    void OnCollisionEnter(Collision c) => TryDealDamage(c);

    void TryDealDamage(Collision collision)
    {
        // Prevent dealing damage too frequently
        if (Time.time - lastHitTime < cooldown) return;

        // Check whether the collided object has a valid helicopter damage zone
        var zone = collision.collider.GetComponent<HelicopterDamageZone>();
        if (zone == null) return;

        // Prevent self-hit (if it belongs to the same helicopter)
        var victimIdentity = collision.collider.GetComponentInParent<HelicopterIdentity>();
        if (victimIdentity != null && attackerIdentity != null && victimIdentity == attackerIdentity)
            return;

        Rigidbody otherRb = collision.rigidbody;
        Vector3 otherVel = Vector3.zero; // Velocity of the hit point on the other object

        if (otherRb != null)
        {
            // Get the impact point if available, otherwise use collider center
            Vector3 hitPoint = (collision.contactCount > 0) ? collision.GetContact(0).point : collision.collider.bounds.center;

            // Get the velocity of the other rigidbody at the hit point
            otherVel = otherRb.GetPointVelocity(hitPoint);
        }

        // Relative impact speed between rotor tip and the other object's hit point
        float impactSpeed = (tipVelocity - otherVel).magnitude;
        if (impactSpeed < minImpactSpeed) return; // Ignore weak impacts

        // Convert impact speed into damage
        float baseDamage = impactSpeed * damagePerSpeedUnit;

        // Apply damage to the target zone
        zone.ApplyDamage(baseDamage, attackerIdentity);

        // Update hit timestamp for cooldown tracking
        lastHitTime = Time.time;
    }
}