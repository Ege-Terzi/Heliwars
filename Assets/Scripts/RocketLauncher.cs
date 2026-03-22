using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class RocketLauncher : MonoBehaviour
{
    [Header("Player Key")]
    public Key fireKey = Key.Space; // Keyboard key used to fire the rocket

    [Header("Setup")]
    public Transform rocketSpawnPoint; // Point where the loaded rocket is attached/spawned
    public GameObject rocketPrefab; // Rocket prefab to instantiate

    [Header("Fire")]
    public float rocketSpeed = 20f; // Speed applied to the rocket when fired

    [Header("Cooldown")]
    public float cooldownSeconds = 3f; // Time to wait before a new rocket is loaded

    [Header("Projectile Layer")]
    public string projectileLayerName = "P1Proj"; // Use "P2Proj" for Player 2

    [Header("Lockouts")]
    public HelicopterController ownerController; // Prevent firing during restricted helicopter states

    [Header("UI")]
    public Button fireButton;        // Button to disable during cooldown
    public TMP_Text cooldownText;    // Text to show remaining cooldown time

    [Header("Fire Sound")]
    public AudioClip fireSound; // Sound played when firing
    public float fireVolume = 1f; // Volume of the fire sound

    private GameObject loadedRocket; // Currently loaded rocket attached to the launcher

    // Cached components belonging to the loaded rocket (valid only while loadedRocket != null)
    private Rigidbody loadedRocketRb; // Rigidbody of the loaded rocket
    private RocketProjectile loadedRocketProj; // Rocket projectile script of the loaded rocket
    private TrailRenderer loadedRocketTrail; // Trail renderer of the loaded rocket
    private Collider[] loadedRocketColliders; // All colliders on the loaded rocket

    private bool canFire = true; // Whether the launcher is currently allowed to fire
    private Coroutine cooldownCo; // Reference to the cooldown coroutine

    void Start()
    {
        // Spawn the first loaded rocket at startup
        SpawnLoadedRocket();
        canFire = true;

        // Clear the cooldown text at startup
        if (cooldownText != null)
            cooldownText.text = "";
    }

    void Update()
    {
        // Get the current keyboard device
        var kb = Keyboard.current;
        if (kb == null) return; // Exit if no keyboard is available

        // Fire when the configured key is pressed this frame
        if (kb[fireKey].wasPressedThisFrame)
            TryFire();
    }

    public void TryFire()
    {
        // Prevent firing while the helicopter is flipping
        if (ownerController != null && ownerController.isFlipping)
            return;

        // Prevent firing during cooldown
        if (!canFire) return;

        // Safety check: do not fire if no rocket is loaded
        if (loadedRocket == null) return;

        // Fire the rocket immediately
        FireNow();
    }

    void FireNow()
    {
        // Until firing, the rocket stays inside the launcher as a child object.
        // When fired, it is detached so the launcher no longer shows a loaded rocket.
        loadedRocket.transform.parent = null;

        // Match the fired rocket rotation to the spawn point
        loadedRocket.transform.rotation = rocketSpawnPoint.rotation;

        // Set projectile layer recursively on the rocket and all children
        SetLayerRecursively(loadedRocket, LayerMask.NameToLayer(projectileLayerName));

        // Use cached trail component if available
        if (loadedRocketTrail != null)
        {
            loadedRocketTrail.Clear();    // Prevent a "jumping trail" artifact on the first frame
            loadedRocketTrail.enabled = true; // Enable trail after launch
        }

        // Enable colliders now that the rocket is leaving the launcher
        if (loadedRocketColliders != null)
        {
            foreach (var c in loadedRocketColliders)
                c.enabled = true;
        }

        // If the projectile script exists, call Arm() (from your previous solution)
        if (loadedRocketProj != null) loadedRocketProj.Arm();

        // Ensure the rocket has a Rigidbody for physics simulation
        if (loadedRocketRb == null)
            loadedRocketRb = loadedRocket.AddComponent<Rigidbody>();

        // Turn off kinematic mode so physics can affect the rocket
        loadedRocketRb.isKinematic = false;

        // Launch the rocket in the local right direction of the spawn point
        loadedRocketRb.linearVelocity = rocketSpawnPoint.right * rocketSpeed;

        // Play the fire sound as a 2D sound
        Play2DSound(fireSound, fireVolume);

        // Clear the launcher reference so it appears empty
        loadedRocket = null;

        // Start the cooldown before the next rocket can be loaded/fired
        StartCooldown();
    }

    void StartCooldown()
    {
        // Block firing during cooldown
        canFire = false;

        // Disable the fire button during cooldown
        if (fireButton != null)
            fireButton.interactable = false;

        // Stop any previous cooldown coroutine before starting a new one
        if (cooldownCo != null) StopCoroutine(cooldownCo);
        cooldownCo = StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        float elapsed = 0f; // Tracks elapsed cooldown time

        // Show the remaining time during the cooldown (rounded up)
        while (elapsed < cooldownSeconds)
        {
            // Increase elapsed time every frame
            elapsed += Time.deltaTime;

            // Calculate remaining cooldown time
            float remaining = Mathf.Max(0f, cooldownSeconds - elapsed);

            // Round up so the UI displays 3, 2, 1 instead of 2.4, 1.3, etc.
            int displayTime = Mathf.CeilToInt(remaining);

            // Update cooldown text if assigned
            if (cooldownText != null)
                cooldownText.text = displayTime.ToString();

            // Wait until the next frame
            yield return null;
        }

        // When the cooldown ends, spawn and show a new loaded rocket
        SpawnLoadedRocket();
        canFire = true;

        // Clear the cooldown text and re-enable the fire button
        if (cooldownText != null)
            cooldownText.text = "";
        if (fireButton != null)
            fireButton.interactable = true;

        // Clear the coroutine reference
        cooldownCo = null;
    }

    void SpawnLoadedRocket()
    {
        // The fire button should be active if cooldown has already finished
        if (fireButton != null && canFire)
            fireButton.interactable = true;

        // Safety: destroy any previous loaded rocket before creating a new one
        if (loadedRocket != null)
            Destroy(loadedRocket);

        // Instantiate the rocket as a child of the spawn point so it stays mounted on the launcher
        loadedRocket = Instantiate(rocketPrefab, rocketSpawnPoint.position, rocketSpawnPoint.rotation, rocketSpawnPoint);

        // Cache frequently used components for faster access later
        loadedRocketTrail = loadedRocket.GetComponentInChildren<TrailRenderer>();
        loadedRocketColliders = loadedRocket.GetComponentsInChildren<Collider>(true);
        loadedRocketProj = loadedRocket.GetComponent<RocketProjectile>();
        loadedRocketRb = loadedRocket.GetComponent<Rigidbody>();

        // Keep colliders disabled while the rocket is loaded
        // so it does not collide with its own helicopter
        if (loadedRocketColliders != null)
        {
            foreach (var c in loadedRocketColliders)
                c.enabled = false;
        }

        // Clear and disable the trail while the rocket is still loaded
        if (loadedRocketTrail != null)
        {
            loadedRocketTrail.Clear();
            loadedRocketTrail.enabled = false;
        }

        // Keep Rigidbody kinematic while loaded (if a Rigidbody already exists)
        if (loadedRocketRb != null) loadedRocketRb.isKinematic = true;

        // While loaded, the projectile script should not be armed yet
        // (we do not call Arm() here)
    }

    void SetLayerRecursively(GameObject obj, int layer)
    {
        // Abort if the layer name was invalid
        if (layer < 0) return;

        // Set layer on this object
        obj.layer = layer;

        // Recursively set the same layer on all children
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    void Play2DSound(AudioClip clip, float volume)
    {
        // Do nothing if no sound clip is assigned
        if (clip == null) return;

        // Create a temporary GameObject to host the AudioSource
        GameObject tempGO = new GameObject("TempFireAudio");
        AudioSource aSource = tempGO.AddComponent<AudioSource>();

        // Configure the audio source
        aSource.clip = clip;
        aSource.volume = volume;
        aSource.spatialBlend = 0f; // 2D sound (not positional)
        aSource.Play();

        // Destroy the temporary object after the clip finishes playing
        Destroy(tempGO, clip.length);
    }
}