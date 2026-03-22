using UnityEngine;

// Spins the visual rotor and optionally the physics rotor
// based on the signed throttle input coming from HelicopterController.
public class RotorSpin : MonoBehaviour
{
    [Header("Spin")]
    // Minimum rotor speed in RPM.
    // Set to 200 if you want it to keep spinning a little even when throttle is 0,
    // or set to 0 if you want it to stop completely.
    public float minRPM = 200f;

    // Maximum rotor speed in RPM when |throttle| = 1.
    public float maxRPM = 1800f;

    // Smoothing factor for how quickly currentRPM approaches targetRPM.
    public float accel = 6f;

    [Header("Axis")]
    // Local axis around which the rotor will rotate.
    public Vector3 localAxis = Vector3.up;

    [Header("Read Throttle From")]
    // Reference to the controller that provides signed throttle input.
    public HelicopterController controller;

    [Header("Physics Rotor (Colliders)")]
    // Assign RotorPhysics here if you want collider/physics rotor
    // to rotate together with the visual rotor.
    public Transform physicsRotor;

    // Current interpolated rotor speed in RPM.
    private float currentRPM;

    void Update()
    {
        // Do nothing if no controller is assigned.
        if (controller == null) return;

        // Signed throttle value in range -1..+1.
        float signedT = controller.GetThrottleSigned();

        // Speed uses the absolute value of throttle.
        float absT = Mathf.Abs(signedT);

        // Calculate target RPM between minRPM and maxRPM based on throttle magnitude.
        float targetRPM = Mathf.Lerp(minRPM, maxRPM, absT);

        // Smoothly move currentRPM toward targetRPM.
        currentRPM = Mathf.Lerp(currentRPM, targetRPM, accel * Time.deltaTime);

        // Rotation direction depends on the sign of the throttle.
        float direction = Mathf.Sign(signedT);

        // If throttle is approximately 0, do not rotate.
        // Even if minRPM is not 0, you can change this behavior if desired.
        if (absT < 0.01f)
            return;

        // Convert RPM to degrees per second.
        // 1 RPM = 360 degrees / 60 seconds = 6 degrees per second.
        float degPerSec = currentRPM * 6f;

        // Rotate the visual rotor in local space.
        transform.Rotate(localAxis, direction * degPerSec * Time.deltaTime, Space.Self);

        // If a physics rotor is assigned, rotate it by the same amount.
        if (physicsRotor != null)
        {
            float delta = direction * degPerSec * Time.deltaTime;
            physicsRotor.Rotate(localAxis, delta, Space.Self);
        }
    }
}