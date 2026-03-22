using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class HelicopterController : MonoBehaviour
{
    [Header("References")]
    public Transform helicopterVisual; // Visual transform used for tilt/rotation effects

    [Header("Player Keys")]
    public Key leftKey = Key.A;   // Move left
    public Key rightKey = Key.D;  // Move right
    public Key upKey = Key.W;     // Throttle +1
    public Key downKey = Key.S;   // Throttle -1

    [Header("Throttle (W/S)")]
    public float throttleUpRate = 1.2f;      // Speed of increasing throttle
    public float throttleDownRate = 1.2f;    // Speed of decreasing throttle
    public float throttleReturnRate = 1.0f;  // Speed of returning throttle to zero

    [Range(-1f, 1f)]
    public float throttle; // Current signed throttle value (-1 to +1)

    [Header("Lift / Descent")]
    public float maxLiftForce = 25f;      // Maximum upward force
    public float maxDownForce = 35f;      // Maximum downward force
    public float verticalDamping = 1.2f;  // Damping applied against vertical velocity

    [Header("Horizontal")]
    public float horizontalForce = 12f;      // Horizontal movement force
    public float maxHorizontalSpeed = 6f;    // Maximum horizontal speed
    public float horizontalDamping = 1.0f;   // Damping applied against horizontal velocity

    [Header("Visual Tilt")]
    public float maxPitchAngle = 15f; // Maximum visual tilt angle
    public float pitchSmooth = 8f;    // Smoothing speed for tilt interpolation

    [Header("Auto Level (Z Rotation -> 0)")]
    public Key autoLevelKey = Key.R;          // Key: R
    public float maxZReturnDegPerSec = 45f;   // 45 degrees per second
    public float zAngleTolerance = 0.5f;      // Consider complete below 0.5 degrees

    [Header("Damage / Hit Reaction")]
    public HelicopterHitReaction hitReaction; // Reference used to check shake/hit state

    [Header("Flip (Y 180° Lock)")]
    public Key flipKey = Key.E;            // Use E for P1, later L for P2
    public float flipDuration = 3f;        // 3 seconds
    public float lockDrag = 20f;           // Drag while locked (shortens impact quickly)
    public float lockAngularDrag = 20f;    // Angular drag while locked
    public bool lockZeroVelocityOnStart = true; // Whether to zero velocities at flip start

    [Header("Input Source")]
    public bool useExternalInput = false; // True when using mobile/UI input instead of keyboard
    bool extAutoLevelHeld; // External/mobile auto-level hold state
    bool extFlipPressed;   // External/mobile flip press flag

    float extX;         // External horizontal input
    float extThrottle;  // External throttle input (-1..+1)

    private Rigidbody rb;  // Cached Rigidbody
    private float xInput;  // Current horizontal input
    public bool isFlipping = false; // Whether the helicopter is currently flipping

    private bool prevUseGravity;     // Stored gravity setting before flip lock
    private float prevDrag;          // Stored drag value before flip lock
    private float prevAngularDrag;   // Stored angular drag value before flip lock

    void Awake()
    {
        // Cache required components/references
        rb = GetComponent<Rigidbody>();
        if (helicopterVisual == null) helicopterVisual = transform;
        if (hitReaction == null) hitReaction = GetComponent<HelicopterHitReaction>();
    }

    void Update()
    {
        // Ignore all other input during flip
        if (isFlipping)
        {
            xInput = 0f;
            return;
        }

        // 1) INPUT SOURCE: Mobile or Keyboard?
        if (useExternalInput)
        {
            // extThrottle behaves like a target input (-1..+1)
            bool upHeld = extThrottle > 0.15f;
            bool downHeld = extThrottle < -0.15f;

            float target = 0f;
            float rate = throttleReturnRate;

            // Determine throttle target and rate based on external input
            if (upHeld && !downHeld) { target = 1f; rate = throttleUpRate; }
            else if (downHeld && !upHeld) { target = -1f; rate = throttleDownRate; }
            else { target = 0f; rate = throttleReturnRate; }

            // Smoothly move throttle toward target
            throttle = Mathf.MoveTowards(throttle, target, rate * Time.deltaTime);

            // Apply external horizontal input
            xInput = extX;

            // Keyboard OR external button hold triggers auto-level
            if ((Keyboard.current != null && Keyboard.current[autoLevelKey].isPressed) || extAutoLevelHeld)
            {
                if (!IsShaking()) AutoLevelZ();
            }

            // If there is a mobile flip request (from button)
            if (extFlipPressed)
            {
                extFlipPressed = false;
                TryFlip();
            }

            // Update helicopter visual tilt based on movement
            UpdateVisualTilt();
            return;
        }

        // 2) KEYBOARD INPUT
        var kb = Keyboard.current;
        if (kb == null) return; // Exit if no keyboard is available

        // Start flip on key press if allowed
        if (!isFlipping && kb[flipKey].wasPressedThisFrame)
        {
            if (!IsShaking()) StartCoroutine(FlipRoutine());
            return;
        }

        bool upK = kb[upKey].isPressed;
        bool downK = kb[downKey].isPressed;

        float targetK = 0f;
        float rateK = throttleReturnRate;

        // Determine throttle target and rate from keyboard input
        if (upK && !downK) { targetK = 1f; rateK = throttleUpRate; }
        else if (downK && !upK) { targetK = -1f; rateK = throttleDownRate; }
        else { targetK = 0f; rateK = throttleReturnRate; }

        // Smoothly update throttle
        throttle = Mathf.MoveTowards(throttle, targetK, rateK * Time.deltaTime);

        // Build horizontal input from left/right keys
        xInput = 0f;
        if (kb[leftKey].isPressed) xInput -= 1f;
        if (kb[rightKey].isPressed) xInput += 1f;

        // Auto-level while key is held and helicopter is not shaking
        if (kb[autoLevelKey].isPressed && !IsShaking()) AutoLevelZ();

        // Update visual tilt every frame
        UpdateVisualTilt();
    }

    void FixedUpdate()
    {
        if (isFlipping)
        {
            // No control forces during flip, but external impacts
            // (such as AddForceAtPosition, etc.) can still affect it.
            // We do not do anything extra here.
            return;
        }

        float forceY = 0f;

        // Convert throttle into upward/downward force
        if (throttle > 0f) forceY = throttle * maxLiftForce;
        else if (throttle < 0f) forceY = throttle * maxDownForce; // negative => downward

        // Apply lift/descent force
        rb.AddForce(Vector3.up * forceY, ForceMode.Force);

        // Apply vertical damping against current vertical velocity
        rb.AddForce(Vector3.down * rb.linearVelocity.y * verticalDamping, ForceMode.Force);

        // Apply horizontal force
        rb.AddForce(Vector3.right * (xInput * horizontalForce), ForceMode.Force);

        // Clamp horizontal speed
        Vector3 v = rb.linearVelocity;
        v.x = Mathf.Clamp(v.x, -maxHorizontalSpeed, maxHorizontalSpeed);
        rb.linearVelocity = v;

        // Apply horizontal damping against current horizontal velocity
        rb.AddForce(Vector3.left * rb.linearVelocity.x * horizontalDamping, ForceMode.Force);
    }

    void UpdateVisualTilt()
    {
        // Exit if no visual transform is assigned
        if (helicopterVisual == null) return;

        float vx = rb.linearVelocity.x; // Current horizontal velocity

        // Stay level if there is no movement
        if (Mathf.Abs(vx) < 0.05f)
        {
            Quaternion current0 = helicopterVisual.localRotation;
            Quaternion desired0 = Quaternion.Euler(0f, 0f, 0f);
            helicopterVisual.localRotation = Quaternion.Slerp(current0, desired0, pitchSmooth * Time.deltaTime);
            return;
        }

        // Convert speed into 0..1 range
        // The faster it moves, the more it tilts
        float speed01 = Mathf.Clamp01(Mathf.Abs(vx) / Mathf.Max(0.0001f, maxHorizontalSpeed));

        // Find the facing direction of the helicopter:
        // In 2.5D, the nose direction is usually "helicopterVisual.right".
        // (If yours is reversed, see note below.)
        float faceSign = Mathf.Sign(helicopterVisual.right.x); // + = facing right, - = facing left

        float moveSign = Mathf.Sign(vx); // + moving right, - moving left

        // If moving in the same direction as the nose, tilt nose down (-),
        // otherwise tilt nose up (+)
        bool movingForwardRelativeToNose = (moveSign == faceSign);

        float dir = movingForwardRelativeToNose ? -1f : +1f;

        // Final target tilt angle
        float targetPitch = dir * (speed01 * maxPitchAngle);

        Quaternion current = helicopterVisual.localRotation;
        Quaternion desired = Quaternion.Euler(0f, 0f, targetPitch);

        // Smoothly interpolate toward target tilt
        helicopterVisual.localRotation = Quaternion.Slerp(current, desired, pitchSmooth * Time.deltaTime);
    }

    void AutoLevelZ()
    {
        // Don't auto-level while being hit/shaken
        if (IsShaking()) return;

        // Unity Euler angles can wrap between 0..360,
        // so we use DeltaAngle to find the shortest path.
        float currentZ = transform.eulerAngles.z;

        // Shortest delta to 0 (example: 350 -> -10)
        float deltaToZero = Mathf.DeltaAngle(currentZ, 0f);

        // Snap if already very close
        if (Mathf.Abs(deltaToZero) <= zAngleTolerance)
        {
            Vector3 e = transform.eulerAngles;
            e.z = 0f;
            transform.eulerAngles = e;

            // Also zero out angular velocity on Z axis
            // (reduces shaking/jitter)
            rb.angularVelocity = new Vector3(rb.angularVelocity.x, rb.angularVelocity.y, 0f);
            return;
        }

        // Maximum angle step that can be applied this frame
        float maxStep = maxZReturnDegPerSec * Time.deltaTime;

        // Step in the direction of deltaToZero (shortest path)
        float step = Mathf.Clamp(deltaToZero, -maxStep, maxStep);

        Vector3 newEulers = transform.eulerAngles;
        newEulers.z = currentZ + step;
        transform.eulerAngles = newEulers;
    }

    public float GetThrottleSigned() => throttle; // Returns current signed throttle value

    public IEnumerator FlipRoutine()
    {
        isFlipping = true; // Lock controller state during flip

        // Save current physics settings
        prevUseGravity = rb.useGravity;
        prevDrag = rb.linearDamping;
        prevAngularDrag = rb.angularDamping;

        // Locking: prevent falling + settle quickly
        rb.useGravity = false;
        rb.linearDamping = lockDrag;
        rb.angularDamping = lockAngularDrag;

        if (lockZeroVelocityOnStart)
        {
            // Optionally clear all motion at the start of flip
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 180° Y rotation over 3 seconds
        Quaternion start = rb.rotation;
        Quaternion end = start * Quaternion.Euler(0f, 180f, 0f);

        float t = 0f;
        while (t < flipDuration)
        {
            t += Time.fixedDeltaTime;
            float a = Mathf.Clamp01(t / flipDuration);

            // Physics-friendly rotation update
            rb.MoveRotation(Quaternion.Slerp(start, end, a));

            yield return new WaitForFixedUpdate();
        }

        // Snap exactly to final target rotation
        rb.MoveRotation(end);

        // Restore previous physics settings
        rb.useGravity = prevUseGravity;
        rb.linearDamping = prevDrag;
        rb.angularDamping = prevAngularDrag;

        isFlipping = false; // Unlock controller state
    }

    public void SetExternalInputs(float x, float throttleSigned)
    {
        // Set external/mobile input values with safe clamping
        extX = Mathf.Clamp(x, -1f, 1f);
        extThrottle = Mathf.Clamp(throttleSigned, -1f, 1f);
    }

    bool IsShaking()
    {
        // Returns true while hit reaction is actively shaking
        return hitReaction != null && hitReaction.IsShaking;
    }

    public void SetAutoLevelHeld(bool held)
    {
        // Called by mobile/UI input when the auto-level button is pressed/released
        extAutoLevelHeld = held;
        if (held)
        {
            // Immediately perform a level action on press as well
            DoAutoLevel();
        }
    }

    public void TryFlip()
    {
        // Prevent flip if already flipping
        if (isFlipping) return;

        // Prevent flip during hit-shake
        if (IsShaking()) return;

        // Start flip sequence
        StartCoroutine(FlipRoutine());
    }

    public void DoAutoLevel()
    {
        // Perform auto-level only if not shaking
        if (!IsShaking()) AutoLevelZ();
    }
}