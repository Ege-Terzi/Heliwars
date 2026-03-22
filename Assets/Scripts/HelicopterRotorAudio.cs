using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class HelicopterRotorAudio : MonoBehaviour
{
    // If a helicopter controller is assigned, the audio will follow its throttle
    // (works for both keyboard and mobile / external input). Otherwise the old
    // keyboard key is used as a fallback.
    public HelicopterController helicopterController; // Optional controller reference used to drive rotor sound
    public Key upKey = Key.UpArrow; // Still editable per player for keyboard fallback

    [Header("Fade Settings")]
    public float fadeSpeed = 2f; // Speed of volume fade in/out

    [Header("Pitch Settings")]
    public float minPitch = 0.8f; // Pitch when throttle/volume is at minimum
    public float maxPitch = 1.5f; // Pitch when throttle/volume is at maximum

    AudioSource audioSource; // Cached AudioSource component
    float targetVolume = 0f; // Desired rotor sound volume
    float currentVolume = 0f; // Smoothed current rotor sound volume

    void Awake()
    {
        // Cache the AudioSource and initialize playback settings
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;   // Rotor sound should loop continuously
        audioSource.volume = 0f;   // Start muted

        // If not set in the inspector, look for a controller on the same object
        if (helicopterController == null)
            helicopterController = GetComponent<HelicopterController>();
    }

    void Update()
    {
        float inputPower = 0f; // 0..1

        if (helicopterController != null)
        {
            // Controller provides a signed throttle; convert it to a positive fraction
            inputPower = Mathf.Max(0f, helicopterController.GetThrottleSigned());
        }
        else
        {
            // Fallback: use keyboard input if no helicopter controller is assigned
            bool upHeld = Keyboard.current != null &&
                          Keyboard.current[upKey].isPressed;
            inputPower = upHeld ? 1f : 0f;
        }

        // Instead of toggling fully on/off, follow the actual power level
        targetVolume = inputPower;

        // Smooth volume change toward the target volume
        currentVolume = Mathf.MoveTowards(
            currentVolume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        // Apply calculated volume to the audio source
        audioSource.volume = currentVolume;

        // Pitch should follow the current volume / throttle level
        audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, currentVolume);

        // Start playing if audio is not playing and volume is high enough
        if (!audioSource.isPlaying && currentVolume > 0.01f)
            audioSource.Play();

        // Stop playing if completely silent
        if (audioSource.isPlaying && currentVolume <= 0.01f)
            audioSource.Stop();
    }
}