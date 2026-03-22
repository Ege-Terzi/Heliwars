using System.Collections;
using TMPro;
using UnityEngine;

// Displays floating damage text above the helicopter on a UI canvas.
public class DamagePopup : MonoBehaviour
{
    // Identity component used to determine the popup color.
    public HelicopterIdentity identity;

    // UI text prefab used for damage display.
    public TMP_Text damageTextPrefab;

    // Screen Space Overlay canvas where the popup will be spawned.
    public Canvas uiCanvas;

    // Root transform of the helicopter, usually Helicopter_Root (the one with Rigidbody).
    public Transform root;

    // World-space offset above the helicopter.
    public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f); // Above the helicopter

    [Header("Anim")]
    // Total lifetime of the popup animation.
    public float lifeTime = 0.8f;

    // How many pixels the text moves upward during its lifetime.
    public float floatUpPixels = 60f;

    // Cached reference to the main camera.
    Camera mainCam;

    void Awake()
    {
        // Auto-find the identity component if it is not assigned.
        if (identity == null)
            identity = GetComponent<HelicopterIdentity>();

        // Default to this transform if no root is assigned.
        if (root == null) root = transform;

        // Cache the main camera reference.
        mainCam = Camera.main;
    }

    public void ShowDamage(int amount)
    {
        // Do nothing if the prefab or canvas is missing.
        if (damageTextPrefab == null || uiCanvas == null) return;

        // Create a new damage text under the UI canvas.
        TMP_Text text = Instantiate(damageTextPrefab, uiCanvas.transform);

        // Set the displayed damage value.
        text.text = $"-{amount}";

        // Use the helicopter's damage color if available, otherwise white.
        text.color = identity != null ? identity.damageColor : Color.white;

        // Start the floating animation.
        StartCoroutine(Animate(text));
    }

    IEnumerator Animate(TMP_Text text)
    {
        float elapsed = 0f;

        while (elapsed < lifeTime)
        {
            elapsed += Time.deltaTime;

            // World → Screen
            Vector3 screenPos = mainCam.WorldToScreenPoint(root.position + worldOffset);

            // Upward floating effect
            screenPos.y += (elapsed / lifeTime) * floatUpPixels;

            // Move the UI text to the calculated screen position.
            text.transform.position = screenPos;

            yield return null;
        }

        // Destroy the popup after the animation ends.
        Destroy(text.gameObject);
    }
}