using UnityEngine;
using UnityEngine.InputSystem;

// Ensures this GameObject has a Rigidbody component.
[RequireComponent(typeof(Rigidbody))]
public class ZRotate : MonoBehaviour
{
    [Header("Auto Level (Z Rotation -> 0)")]
    // Key used to trigger automatic leveling on the Z axis.
    public Key autoLevelKey = Key.R;          // Key: R

    // Maximum return speed in degrees per second while leveling.
    public float maxZReturnDegPerSec = 45f;   // 45 degrees per second

    // If the remaining Z angle is below this value, consider it aligned.
    public float zAngleTolerance = 0.5f;      // Values below 0.5 degrees count as done

    [Header("Lockouts")]
    // Reference to the owning helicopter controller.
    public HelicopterController ownerController;

    // Cached Rigidbody reference.
    private Rigidbody rb;

    // Called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        // Cache the Rigidbody component on startup.
        rb = GetComponent<Rigidbody>();
    }

    // Called once per frame.
    void Update()
    {
        // Run auto-level only if:
        // - the controller exists,
        // - the helicopter is not currently flipping,
        // - the keyboard is available,
        // - and the configured auto-level key is being held.
        if (ownerController != null && !ownerController.isFlipping && Keyboard.current != null && Keyboard.current[autoLevelKey].isPressed)
        {
            AutoLevelZ();
        }
    }

    void AutoLevelZ()
    {
        // Unity Euler angles can wrap between 0..360,
        // so we use DeltaAngle to find the shortest path.
        float currentZ = transform.eulerAngles.z;

        // Shortest difference to 0 (example: 350 -> -10).
        float deltaToZero = Mathf.DeltaAngle(currentZ, 0f);

        // If already very close, snap directly to 0.
        if (Mathf.Abs(deltaToZero) <= zAngleTolerance)
        {
            Vector3 e = transform.eulerAngles;
            e.z = 0f;
            transform.eulerAngles = e;

            // Also reset angular velocity on the Z axis to reduce jitter.
            rb.angularVelocity = new Vector3(rb.angularVelocity.x, rb.angularVelocity.y, 0f);
            return;
        }

        // Maximum angle that can be applied during this frame.
        float maxStep = maxZReturnDegPerSec * Time.deltaTime;

        // Take a step in the direction of deltaToZero (shortest path).
        float step = Mathf.Clamp(deltaToZero, -maxStep, maxStep);

        // Apply the updated Z rotation.
        Vector3 newEulers = transform.eulerAngles;
        newEulers.z = currentZ + step;
        transform.eulerAngles = newEulers;
    }

}