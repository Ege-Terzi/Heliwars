using UnityEngine;

// Defines the different damageable helicopter parts.
public enum HelicopterPart { Body, Tail, Foot }

// Handles damage applied to a specific helicopter part
// and forwards the final calculated damage to the main health component.
public class HelicopterDamageZone : MonoBehaviour
{
    // Which part of the helicopter this zone represents.
    public HelicopterPart part;

    // Multiplier applied to incoming base damage for this zone.
    public float damageMultiplier = 1f;

    // Reference to the parent helicopter's health component.
    private HelicopterHealth health;

    // Reference to the parent helicopter's damage popup component.
    private DamagePopup popup;

    // Reference to the parent helicopter's identity component.
    private HelicopterIdentity myIdentity;

    void Awake()
    {
        // Find required components from the parent helicopter object.
        health = GetComponentInParent<HelicopterHealth>();
        popup = GetComponentInParent<DamagePopup>();
        myIdentity = GetComponentInParent<HelicopterIdentity>();
    }

    public void ApplyDamage(float baseDamage, HelicopterIdentity attacker)
    {
        // Exit if no health component is available.
        if (health == null) return;

        // Calculate final damage using the zone multiplier and additional scaling.
        float final = baseDamage * damageMultiplier * 0.2f;
        int dmgInt = Mathf.Max(1, Mathf.RoundToInt(final));

        // Debug: who hit whom?
        string attackerName = attacker != null ? attacker.DisplayName : "Unknown";
        string victimName = myIdentity != null ? myIdentity.DisplayName : gameObject.name;

        Debug.Log($"DAMAGE: {attackerName} -> {victimName} | part={part} x{damageMultiplier} | dmg={dmgInt}");

        // Reduce health
        health.TakeDamage(dmgInt);

        // Popup
        if (popup != null)
            popup.ShowDamage(dmgInt);
    }
}