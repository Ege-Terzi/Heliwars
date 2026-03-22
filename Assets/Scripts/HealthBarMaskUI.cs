using UnityEngine;
using TMPro;

// Updates a masked health bar UI and optional text
// based on the assigned HelicopterHealth component.
public class HealthBarMaskUI : MonoBehaviour
{
    [Header("Target")]
    // Health component that this UI will observe.
    public HelicopterHealth targetHealth;

    [Header("UI References")]
    // RectTransform of the mask object.
    public RectTransform maskRect;

    // Optional text field that displays current and max health.
    public TMP_Text text;

    [Header("Direction")]
    // If false, the bar shrinks from left to right.
    // If true, the bar shrinks from right to left. (P2 = true)
    public bool shrinkFromRight = false;

    void Start()
    {
        // Make sure the mask reference is assigned.
        if (maskRect == null)
        {
            Debug.LogError("maskRect is not assigned!");
            enabled = false;
            return;
        }

        // Subscribe to health change events.
        if (targetHealth != null)
            targetHealth.OnHealthChanged += UpdateUI;

        // Initialize the UI immediately with the current health values.
        if (targetHealth != null)
            UpdateUI(targetHealth.currentHealth, targetHealth.maxHealth);
    }

    void UpdateUI(int current, int max)
    {
        // Calculate normalized health ratio.
        float ratio = (max <= 0) ? 0f : (float)current / max;
        ratio = Mathf.Clamp01(ratio);

        // The mask should be fully stretched: Min(0,0) Max(1,1)
        // We will only crop the X side.
        Vector2 min = maskRect.anchorMin;
        Vector2 maxA = maskRect.anchorMax;

        // Keep full vertical stretch.
        min.y = 0f;  maxA.y = 1f;

        if (!shrinkFromRight)
        {
            // Left to right: 0..ratio
            min.x = 0f;
            maxA.x = ratio;
        }
        else
        {
            // Right to left: (1-ratio)..1
            min.x = 1f - ratio;
            maxA.x = 1f;
        }

        // Apply new anchor values to resize the mask.
        maskRect.anchorMin = min;
        maskRect.anchorMax = maxA;

        // When stretched, these should stay at 0 to prevent shifting.
        maskRect.offsetMin = Vector2.zero;
        maskRect.offsetMax = Vector2.zero;

        // Update the text display if assigned.
        if (text != null)
            text.text = $"{current} / {max}";
    }

    void OnDestroy()
    {
        // Unsubscribe from the event to avoid dangling references.
        if (targetHealth != null)
            targetHealth.OnHealthChanged -= UpdateUI;
    }
}