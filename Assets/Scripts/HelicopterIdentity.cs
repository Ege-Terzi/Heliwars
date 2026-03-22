using UnityEngine;

// Identifies which team this helicopter belongs to
// and stores simple presentation-related settings.
public enum TeamId { P1, P2 }

public class HelicopterIdentity : MonoBehaviour
{
    // Team assignment for this helicopter.
    public TeamId team = TeamId.P1;

    // Prefab to spawn when this helicopter is destroyed.
    public GameObject deathExplosionPrefab;

    // Color of the damage text.
    public Color damageColor = Color.cyan;

    // Display name shown for this object.
    // You can replace this with fixed values like "P1" or "P2" if you want.
    public string DisplayName => gameObject.name;
}