using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class FPSCount : MonoBehaviour
{
    public TMP_Text fpsText; // UI text used to display the current FPS

    float timer;  // Accumulates unscaled time for FPS calculation
    int frames;   // Counts rendered frames during the timer interval

    [Header("Post Process")]
    public Volume globalVolume; // Reference to the global post-processing volume

    [Header("Helicopter Renderers")]
    public Renderer[] helicopterRenderers; // Renderers whose materials may be simplified on mobile

    [Header("Materials")]
    public Material mobileSimpleLitMaterial;   // Material created with URP/Simple Lit
    public Material desktopMaterial;           // Material used on PC (optional)

    public bool onlyOnMobile = true; // If true, optimization logic runs only on mobile platforms

    void Awake()
    {
        // Set a high target frame rate and disable VSync for more direct FPS measurement
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;

        // Exit early if this optimization should only run on mobile and the current platform is not mobile
        if (onlyOnMobile && !Application.isMobilePlatform) return;

        // Replace helicopter materials at runtime with simpler URP Simple Lit materials
        foreach (var r in helicopterRenderers)
        {
            if (r == null) continue; // Skip missing renderer references

            var mats = r.materials; // Creates material instances (good for runtime changes)
            for (int i = 0; i < mats.Length; i++)
            {
                Material oldMat = mats[i];
                if (oldMat == null) continue; // Skip missing material slots

                // Create a new Simple Lit material
                Shader simpleLit = Shader.Find("Universal Render Pipeline/Simple Lit");
                if (simpleLit == null) continue; // Skip if shader is not found

                Material newMat = new Material(simpleLit);

                // Copy texture (_BaseMap is used by URP Lit and most shaders)
                if (oldMat.HasProperty("_BaseMap") && newMat.HasProperty("_BaseMap"))
                    newMat.SetTexture("_BaseMap", oldMat.GetTexture("_BaseMap"));
                else if (oldMat.HasProperty("_MainTex") && newMat.HasProperty("_BaseMap"))
                    newMat.SetTexture("_BaseMap", oldMat.GetTexture("_MainTex"));

                // Copy color
                if (oldMat.HasProperty("_BaseColor") && newMat.HasProperty("_BaseColor"))
                    newMat.SetColor("_BaseColor", oldMat.GetColor("_BaseColor"));
                else if (oldMat.HasProperty("_Color") && newMat.HasProperty("_BaseColor"))
                    newMat.SetColor("_BaseColor", oldMat.GetColor("_Color"));

                // (Optional) Simplify smoothness/metallic appearance
                if (newMat.HasProperty("_Smoothness")) newMat.SetFloat("_Smoothness", 0.1f);

                // Replace the current material slot with the simplified material
                mats[i] = newMat;
            }

            // Reassign the modified material array back to the renderer
            r.materials = mats;
        }
    }

    void DisableBloom()
    {
        // Exit if no volume or profile is assigned
        if (globalVolume == null || globalVolume.profile == null) return;

        // Find the Bloom override and disable it
        if (globalVolume.profile.TryGet(out Bloom bloom))
        {
            bloom.active = false;
        }
    }

    void SwapHelicopterMaterials(Material mat)
    {
        // Exit if no material is given or renderer array is missing
        if (mat == null || helicopterRenderers == null) return;

        foreach (var r in helicopterRenderers)
        {
            if (r == null) continue; // Skip missing renderer references

            // If there are multiple materials, replace all of them
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                mats[i] = mat;

            // Reassign updated shared materials back to the renderer
            r.sharedMaterials = mats;
        }
    }

    void Update()
    {
        // Count frames and accumulate unscaled time
        frames++;
        timer += Time.unscaledDeltaTime;

        // Update FPS text once per second
        if (timer >= 1f)
        {
            int fps = Mathf.RoundToInt(frames / timer);
            fpsText.text = "FPS: " + fps;

            // Reset counters for the next interval
            frames = 0;
            timer = 0f;
        }
    }
}