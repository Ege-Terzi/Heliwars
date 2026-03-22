using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileHelicopterInput_JoystickPack : MonoBehaviour
{
    [Header("Target")]
    public HelicopterController helicopter; // Target helicopter controller that will receive mobile input
    public RocketLauncher launcher; // Target rocket launcher used by the fire button

    [Header("Joystick Pack")]
    public Joystick joystick; // Joystick Pack joystick reference for movement/throttle input

    [Header("Buttons")]
    public Button btnFire; // Button used to fire rockets
    public Button btnFlip; // Button used to trigger helicopter flip

    [Header("Auto-level")]
    public Button btnAutoLevel; // Press and hold to auto-level

    [Header("Tuning")]
    public float deadzone = 0.12f; // Small joystick input threshold ignored to prevent drift/noise

    void Start()
    {
        // Enable external/mobile input mode on the helicopter
        if (helicopter != null)
            helicopter.useExternalInput = true;

        // Bind fire button click to launcher fire request
        if (btnFire) btnFire.onClick.AddListener(() => { if (launcher) launcher.TryFire(); });

        // Bind flip button click to helicopter flip request
        if (btnFlip) btnFlip.onClick.AddListener(() => { if (helicopter) helicopter.TryFlip(); });

        // Set up auto-level hold behavior
        if (btnAutoLevel)
        {
            // Add or fetch an EventTrigger component
            var trigger = btnAutoLevel.gameObject.GetComponent<EventTrigger>();
            if (trigger == null) trigger = btnAutoLevel.gameObject.AddComponent<EventTrigger>();

            // Pointer down starts auto-level hold
            var entryDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entryDown.callback.AddListener((data) => { if (helicopter) helicopter.SetAutoLevelHeld(true); });
            trigger.triggers.Add(entryDown);

            // Pointer up stops auto-level hold
            var entryUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entryUp.callback.AddListener((data) => { if (helicopter) helicopter.SetAutoLevelHeld(false); });
            trigger.triggers.Add(entryUp);
        }
    }

    void OnDisable()
    {
        // Safety: clear auto-level hold state when this component is disabled
        if (helicopter != null)
            helicopter.SetAutoLevelHeld(false);
    }

    void Update()
    {
        // Exit if required references are missing
        if (helicopter == null || joystick == null) return;

        // If the player releases the auto-level button while the joystick is active,
        // we may still want to clear the held state on the helicopter (safety).
        // (Optional - ensures the state isn't stuck if the UI fails to send the up event)
        // No change needed here unless you want a fallback.

        // Read joystick horizontal and vertical input
        float x = joystick.Horizontal;
        float y = joystick.Vertical;

        // Apply deadzone so tiny accidental inputs are ignored
        if (Mathf.Abs(x) < deadzone) x = 0f;
        if (Mathf.Abs(y) < deadzone) y = 0f;

        // Send external input values to the helicopter
        helicopter.SetExternalInputs(x, y);
    }
}