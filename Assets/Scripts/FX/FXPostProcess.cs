using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FXPostProcess : MonoBehaviour
{
    private Volume volume;
    private Vignette vignette;
    private PlayerController player;
    // smoothed low health part...
    private float intensity;

    // jump to peak, hold, then fade
    private float flashPeak;
    private float flashHold;
    // 0 == start fading, 1 == done
    private float flashFade01 = 1f;

    public static FXPostProcess Instance { get; private set; }

    public static float VignetteIntensity { get; private set; }

    void Awake()
    {
        Instance = this;
        volume = gameObject.AddComponent<Volume>();
        volume.isGlobal = true;

        // making postprocessing volume at runtime, maybe should just make in editor to add other effects
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.name = "FX Runtime Profile";
        vignette = profile.Add<Vignette>(true);
        vignette.intensity.value = 0f;
        volume.profile = profile;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (volume != null && volume.profile != null) Destroy(volume.profile);
    }



    // amount 0..1 scale by strength
    public void Flash(float amount)
    {
        VignetteFlashSettings f = FXSettings.Instance.vignetteFlash;
        float peak = Mathf.Clamp01(amount * f.strengthScale);
        // update only if bigger than existing
        if (peak <= 0f || peak < CurrentFlash()) return;

        flashPeak = peak;
        flashHold = f.holdTime;
        flashFade01 = 0f;
    }

    void Update()
    {
        FXSettings fx = FXSettings.Instance;
        LowHealthVignetteSettings s = fx.lowHealthVignette;
        VignetteFlashSettings f = fx.vignetteFlash;
        bool lowOn = fx.masterEnabled && s.enabled;
        bool flashOn = fx.masterEnabled && f.enabled;

        if (lowOn || flashOn) EnablePostOnCamera();

        float target = lowOn ? TargetIntensity(s) : 0f;

        // power of e, maybe could use something else?
        float t = s.smoothing <= 0f ? 1f : 1f - Mathf.Exp(-s.smoothing * Time.unscaledDeltaTime);
        // fade in, interpolate intensity from time scale
        intensity = Mathf.Lerp(intensity, target, t);

        // flash is not smoothed, it should pop in
        UpdateFlash(f.fadeTime);

        float flash = flashOn ? CurrentFlash() : 0f;

        float total = intensity + flash;
        if (flash > 0f) total = Mathf.Min(total, Mathf.Max(f.maxIntensity, intensity));
        VignetteIntensity = total;

        // color leans toward the flash color by how much of the vignette is flash
        float flashShare = total > 0.001f ? Mathf.Clamp01(flash / total) : 0f;

        vignette.active = total > 0.001f;
        vignette.intensity.value = total;

        vignette.color.value = Color.Lerp(s.color, f.color, flashShare);
        vignette.smoothness.value = s.smoothness;
        vignette.rounded.value = s.rounded;
    }

    private void UpdateFlash(float ft)
    {
        if (flashFade01 >= 1f) return;
        // hold while hitstop freezes the game, like the sprite hit flash
        if (Hitstop.IsActive) return;

        float dt = Time.unscaledDeltaTime;
        if (flashHold > 0f)
        {
            flashHold -= dt;
            return;
        }
        flashFade01 = Mathf.Min(1f, flashFade01 + dt / Mathf.Max(0.01f, ft));
    }

    // really need to add in my old tween library
    private float CurrentFlash()
    {
        if (flashFade01 >= 1f) return 0f;
        float k = 1f - flashFade01;
        return flashPeak * k * k;
    }

    private float TargetIntensity(LowHealthVignetteSettings s)
    {
        float health01 = PlayerHealth01();
        if (health01 >= s.startBelowHealth) return 0f;

        // 0 at startBelowHealth, 1 at zero health, curve it
        float danger = 1f - Mathf.InverseLerp(0f, s.startBelowHealth, health01);
        danger = Mathf.Pow(danger, s.exponent);
        float value = Mathf.Lerp(s.minIntensity, s.maxIntensity, danger);

        // "heartbeat" pulse when low health
        if (s.pulseAmount > 0f && health01 > 0f && health01 <= s.pulseBelowHealth)
        {
            // wobble it and bias it
            float beat = Mathf.Sin(Time.unscaledTime * s.pulseRate * 2f * Mathf.PI) * 0.5f + 0.5f;
            value += beat * s.pulseAmount;
        }

        return Mathf.Clamp01(value);
    }

    // 1 == full hp, 0 == dead
    // should probably source this in a cleaner way, but this is helper for now
    private float PlayerHealth01()
    {
        if (player == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) player = go.GetComponent<PlayerController>();
            if (player == null) return 1f;
        }
        if (player.maxHealth <= 0f) return 1f;
        // clamp for scaling it
        return Mathf.Clamp01(player.health / player.maxHealth);
    }

    private static void EnablePostOnCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
        if (data != null && !data.renderPostProcessing) data.renderPostProcessing = true;
    }
}
