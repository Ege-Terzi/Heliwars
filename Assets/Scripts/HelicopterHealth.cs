using UnityEngine;

// Manages the helicopter's health, damage handling,
// death effects, and health change notifications.
public class HelicopterHealth : MonoBehaviour
{
    // Maximum health value of the helicopter.
    public int maxHealth = 1000;

    // Current health value of the helicopter.
    public int currentHealth;

    // Reference to the damage popup component used to display damage numbers.
    public DamagePopup popup;

    // Event invoked whenever health changes.
    // Parameters: currentHealth, maxHealth
    public System.Action<int, int> OnHealthChanged;

    void Awake()
    {
        // Initialize health to full at startup.
        currentHealth = maxHealth;

        // Notify listeners immediately with the initial health state.
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // Auto-find the DamagePopup component if it was not assigned in the Inspector.
        if (popup == null) popup = GetComponent<DamagePopup>();
    }

    public void TakeDamage(int damage)
    {
        // Reduce health by the incoming damage amount.
        currentHealth -= damage;

        // Clamp health so it never goes below 0 or above maxHealth.
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Show damage text if a popup component exists.
        popup?.ShowDamage(damage);

        // Notify listeners that health has changed.
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // If health reaches 0 or below, destroy the helicopter.
        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        // Explosion effect
        var id = GetComponent<HelicopterIdentity>();
        if (id != null && id.deathExplosionPrefab != null)
        {
            Instantiate(id.deathExplosionPrefab, transform.position, Quaternion.identity);
        }

        // Destroy the helicopter
        Destroy(gameObject);
    }
}