using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

// Every gameplay moment that can trigger FX.
// Needs value in enum here here and  matching field in FXEventTable (+ a case in Get)
// FX.Play(FXEvent.EventName, target).
// Simplify? Maybe this isn't how this should work? limiting?
public enum FXEvent
{
    EnemyHit,
    EnemyKilled,
    PlayerHit,
    PlayerDeath,
    Possession,
    PlayerShoot,
    HeadExplode,
    EnemyShoot,
    PlayerStep,
    EnemyStep,
    PlayerCaseEject,
    HeadThrow,
    HeadMiss,
    HeadBonk,
}

// enum for sounds an event can play... this might be too limiting
// need to add value here and a soundsettings field in the FXSettings, and a new case in GetSound
public enum SoundId
{
    None = 0,
    Hit = 1,   // values match the old "hitSound" checkbox (0/1) so existing settings carry over
    Shoot = 2,
    HeadSwap = 3,
    Step = 4,
    HeadThrow = 5,
    HeadMiss = 6,
    HeadBonk = 7,
}

// mix group bus, each has own volume,mixer group, voices
public enum SoundBus
{
    Player,
    Enemy,
}

// Which way an event's particle prefab sprays (it sprays along its local +X).
public enum ParticleDirection
{
    AgainstHit,
    AlongHit,
    Fixed,
}

[CreateAssetMenu(fileName = "FXSettings", menuName = "FX/FX Settings")]
public class FXSettings : ScriptableObject
{
    public const string ResourcePath = "FXSettings";
    public bool masterEnabled = true;

    [Header("Effect modules")]
    public HitFlashSettings hitFlash = new HitFlashSettings { toggleKey = KeyCode.F2 };
    public ScreenShakeSettings screenShake = new ScreenShakeSettings { toggleKey = KeyCode.F3 };
    public SoundSettings hitSound = new SoundSettings { toggleKey = KeyCode.F10 };
    public SoundSettings shootSound = new SoundSettings { volume = 0.6f, maxVoices = 6, toggleKey = KeyCode.F10 };
    public SoundSettings headSwapSound = new SoundSettings { volume = 0.6f, maxVoices = 2, toggleKey = KeyCode.F10 };
    public SoundSettings headThrowSound = new SoundSettings { volume = 0.8f, maxVoices = 2, toggleKey = KeyCode.F10 };
    public SoundSettings headMissSound = new SoundSettings { volume = 0.8f, maxVoices = 2, toggleKey = KeyCode.F10 };
    public SoundSettings headBonkSound = new SoundSettings { volume = 0.8f, maxVoices = 2, toggleKey = KeyCode.F10 };
    public SoundSettings footstepSound = new SoundSettings { volume = 0.35f, maxVoices = 4, toggleKey = KeyCode.F11 };
    public FootstepSettings footsteps = new FootstepSettings { toggleKey = KeyCode.F11 };
    public SoundMixSettings soundMix = new SoundMixSettings();
    public HitstopSettings hitstop = new HitstopSettings { toggleKey = KeyCode.F4 };
    public CameraKickSettings cameraKick = new CameraKickSettings { toggleKey = KeyCode.F5 };
    public CameraAimSettings cameraAim = new CameraAimSettings { toggleKey = KeyCode.F6 };
    public LowHealthVignetteSettings lowHealthVignette = new LowHealthVignetteSettings { toggleKey = KeyCode.F9 };
    public VignetteFlashSettings vignetteFlash = new VignetteFlashSettings { toggleKey = KeyCode.F9 };
    public ParticleSettings particles = new ParticleSettings { toggleKey = KeyCode.F7 };
    public MuzzleFlashSettings muzzleFlash = new MuzzleFlashSettings { toggleKey = KeyCode.F8 };
    public BulletImpactSettings bulletImpact = new BulletImpactSettings { toggleKey = KeyCode.F8 };
    public CursorSettings cursor = new CursorSettings { toggleKey = KeyCode.F12 };

    [Header("Events -> effects")]
    public FXEventTable events = new FXEventTable();

    public SoundSettings GetSound(SoundId id)
    {
        switch (id)
        {
            case SoundId.Hit: return hitSound;
            case SoundId.Shoot: return shootSound;
            case SoundId.HeadSwap: return headSwapSound;
            case SoundId.Step: return footstepSound;
            case SoundId.HeadThrow: return headThrowSound;
            case SoundId.HeadMiss: return headMissSound;
            case SoundId.HeadBonk: return headBonkSound;
            default: return null;
        }
    }

    private static FXSettings instance;
    public static FXSettings Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<FXSettings>(ResourcePath);
                if (instance == null)
                {
                    Debug.LogWarning("FXSettings asset not found in Resources; using defaults.");
                    instance = CreateInstance<FXSettings>();
                }
            }
            return instance;
        }
    }
}

// effect models should have one class per effect.
// base for every effect module to toggle it on or off
[Serializable]
public class FXModule
{
    public bool enabled = true;
    public KeyCode toggleKey = KeyCode.None;
}

[Serializable]
public class HitFlashSettings : FXModule
{
    [Tooltip("How many rendered frames the sprite stays flashed.")]
    [Range(1, 10)] public int frames = 2;
    public Color color = Color.white;
}

[Serializable]
public class ScreenShakeSettings : FXModule
{
    [Tooltip("Max positional offset (world units) at full trauma.")]
    [Range(0f, 2f)] public float maxOffset = 0.5f;
    [Tooltip("Max roll (degrees) at full trauma.")]
    [Range(0f, 15f)] public float maxAngle = 3f;
    [Tooltip("Perlin noise sample speed. Higher = faster wobble.")]
    [Range(1f, 60f)] public float frequency = 25f;
    [Tooltip("Trauma lost per second.")]
    [Range(0.1f, 5f)] public float decayPerSecond = 1.5f;
    [Tooltip("Shake = trauma ^ exponent. Higher = small hits are subtler.")]
    [Range(1f, 3f)] public float exponent = 2f;
    [Tooltip("Global multiplier on all trauma added by events.")]
    [Range(0f, 2f)] public float traumaScale = 1f;
}

// event bindings is what each gameplay event triggers... needs new field per new effect module.
public enum VoiceLimitMode
{
    // newest hit cuts off the oldest one playing
    StealOldest,
    // new hits skipped while all voices are busy
    DropNew,
    None
}

// make this for all SFX?
[Serializable]
public class SoundSettings : FXModule
{
    [Tooltip("Clips picked at random per play")]
    public AudioClip[] clips = new AudioClip[0];
    [Tooltip("Avoid repeat playing sfx")]
    public bool avoidRepeat = true;
    [Tooltip("Optional mixer group override")]
    public AudioMixerGroup mixerGroup;
    [Range(0f, 1f)] public float volume = 0.8f;
    [Tooltip("Random pitch range: 0.1 = +-10%")]
    [Range(0f, 0.5f)] public float pitchVariance = 0.1f;
    [Tooltip("Max sound playing at once per bus")]
    [Range(1, 16)] public int maxVoices = 4;
    [Tooltip("What happens if voice plays while all voices are playing")]
    public VoiceLimitMode whenFull = VoiceLimitMode.StealOldest;
}

[Serializable]
public class HitstopSettings : FXModule
{
    [Tooltip("Time scale during stop")]
    [Range(0f, 1f)] public float timeScale = 0f;
    [Tooltip("Max limit in seconds on any single stop")]
    [Range(0f, 0.5f)] public float maxDuration = 0.2f;
}

[Serializable]
public class CameraKickSettings : FXModule
{
    [Tooltip("Spring speed (Hz, steps/sec). Higher == snappier return.")]
    [Range(1f, 20f)] public float frequency = 6f;
    [Tooltip("1 == returns without overshoot, lower == springier wobble back.")]
    [Range(0.1f, 1.5f)] public float dampingRatio = 0.55f;
    [Tooltip("Cap on how far the camera can be kicked")]
    [Range(0f, 2f)] public float maxOffset = 0.6f;
    [Tooltip("Global multiplier on all kicks added by events")]
    [Range(0f, 3f)] public float strengthScale = 1f;
}

[Serializable]
public class CameraAimSettings : FXModule
{
    [Range(0f, 5f)] public float maxOffset = 1.5f;
    [Range(0f, 0.9f)] public float deadZone = 0.15f;
    [Range(0.25f, 4f)] public float exponent = 1.5f;
    [Range(0f, 30f)] public float smoothing = 6f;
    public bool recenterWhenUnfocused = true;
}

[Serializable]
public class LowHealthVignetteSettings : FXModule
{
    public Color color = new Color(0.35f, 0f, 0f, 1f);
    [Range(0f, 1f)] public float startBelowHealth = 0.6f;
    [Range(0f, 1f)] public float minIntensity = 0.15f;
    [Range(0f, 1f)] public float maxIntensity = 0.5f;
    [Range(0.25f, 4f)] public float exponent = 1.5f;
    [Range(0.01f, 1f)] public float smoothness = 0.4f;
    public bool rounded = false;
    [Range(0f, 30f)] public float smoothing = 4f;
    [Header("Heartbeat")]
    [Range(0f, 1f)] public float pulseBelowHealth = 0.25f;
    [Range(0f, 0.5f)] public float pulseAmount = 0.08f;
    [Range(0.1f, 5f)] public float pulseRate = 1.3f;
}

[Serializable]
public class VignetteFlashSettings : FXModule
{
    public Color color = new Color(0.8f, 0f, 0f, 1f);
    [Range(0f, 0.3f)] public float holdTime = 0.04f;
    [Tooltip("Seconds to fade after hold")]
    [Range(0.01f, 1.5f)] public float fadeTime = 0.35f;
    [Range(0f, 3f)] public float strengthScale = 1f;
    [Range(0f, 1f)] public float maxIntensity = 0.7f;
}

[Serializable]
public class MuzzleFlashSettings : FXModule
{
    [Tooltip("Sprite prefab spawned at the firing point, pointing along its local +X")]
    public GameObject prefab;
    [Tooltip("Seconds on screen (real time). ~0.05 == about 3 frames at 60fps")]
    [Range(0.01f, 0.3f)] public float lifetime = 0.05f;
    [Range(0.1f, 3f)] public float scale = 1f;
    [Tooltip("Random +- fraction of scale per shot")]
    [Range(0f, 0.5f)] public float scaleVariance = 0.15f;
    [Tooltip("Random +- degrees of spin per shot")]
    [Range(0f, 180f)] public float randomRotation = 20f;
    [Tooltip("Push the flash forward from the firing point (world units)")]
    [Range(-0.5f, 0.5f)] public float forwardOffset = 0.05f;
    [Tooltip("Parent to the firing point so it moves with the gun")]
    public bool followFiringPoint = true;
}

[Serializable]
public class BulletImpactSettings : FXModule
{
    public Sprite[] frames = new Sprite[0];
    [Range(1f, 60f)] public float fps = 24f;
    [Range(0.1f, 10f)] public float scale = 4f;
    [Tooltip("Random +- degrees of spin per impact")]
    [Range(0f, 180f)] public float randomRotation = 25f;
    [Range(-2f, 2f)] public float backOffset = 0.35f;
    public int sortingOrder = 10;
}

[Serializable]
public class FootstepSettings : FXModule
{
    [Range(0.05f, 1f)] public float minInterval = 0.3f;
    [Range(0.05f, 1f)] public float maxInterval = 0.4f;
}

[Serializable]
public class CursorSettings : FXModule
{
    public Sprite sprite;
    public Color color = Color.white;
    [Range(1f, 10f)] public float scale = 1f;
}

[Serializable]
public class ParticleSettings : FXModule
{
}

// should I use built in mixer? audio sources?
[Serializable]
public class SoundMixSettings
{
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Tooltip("Sounds on the Player bus")]
    [Range(0f, 1f)] public float playerVolume = 1f;
    [Tooltip("Sounds on the Enemy bus")]
    [Range(0f, 1f)] public float enemyVolume = 0.45f;
    [Tooltip("optional route the bus through an AudioMixer group")]
    public AudioMixerGroup playerMixerGroup;
    public AudioMixerGroup enemyMixerGroup;

    public float Volume(SoundBus bus) => masterVolume * (bus == SoundBus.Enemy ? enemyVolume : playerVolume);
    public AudioMixerGroup Group(SoundBus bus) => bus == SoundBus.Enemy ? enemyMixerGroup : playerMixerGroup;
}

// kinda silly, overall config for all event types, should find a a way to simplify all of this
[Serializable]
public class FXEventConfig
{
    public bool enabled = true;
    public bool hitFlash = true;
    [Range(0f, 1f)] public float shakeTrauma = 0f;
    public SoundId sound = SoundId.None;
    public SoundBus soundBus = SoundBus.Player;
    [Tooltip("Hitstop length in real seconds. 0 = none.")]
    [Range(0f, 0.3f)] public float hitstop = 0f;
    [Range(-1f, 1f)] public float cameraKick = 0f;
    [Tooltip("Particle prefab spawned at target")]
    public GameObject particles;
    public ParticleDirection particleDirection = ParticleDirection.AgainstHit;
    [Tooltip("Vignette flash strength (0..1). 0 = none.")]
    [Range(0f, 1f)] public float vignetteFlash = 0f;
    [Tooltip("Spawn the muzzle flash at the target (pass the firing point as target)")]
    public bool muzzleFlash = false;

    public FXEventConfig() { }
    public FXEventConfig(bool hitFlash, float shakeTrauma, SoundId sound = SoundId.None, float hitstop = 0f, float cameraKick = 0f)
    {
        this.hitFlash = hitFlash;
        this.shakeTrauma = shakeTrauma;
        this.sound = sound;
        this.hitstop = hitstop;
        this.cameraKick = cameraKick;
    }
}

[Serializable]
public class FXEventTable
{
    public FXEventConfig enemyHit = new FXEventConfig(true, 0.15f, SoundId.Hit, 0.03f, 0.05f);
    public FXEventConfig enemyKilled = new FXEventConfig(false, 0.3f, SoundId.None, 0.06f, 0.1f);
    public FXEventConfig playerHit = new FXEventConfig(true, 0.4f, SoundId.Hit, 0.08f, 0.3f) { vignetteFlash = 0.35f };
    public FXEventConfig playerDeath = new FXEventConfig(false, 1f, SoundId.None, 0.2f, 0.4f) { vignetteFlash = 0.6f };
    public FXEventConfig possession = new FXEventConfig(false, 0.5f, SoundId.HeadSwap, 0.05f);
    public FXEventConfig playerShoot = new FXEventConfig(false, 0f, SoundId.Shoot, 0f, -0.08f) { muzzleFlash = true };
    public FXEventConfig headExplode = new FXEventConfig(false, 0.35f, SoundId.Hit, 0.06f);
    public FXEventConfig enemyShoot = new FXEventConfig(false, 0f, SoundId.Shoot) { soundBus = SoundBus.Enemy, muzzleFlash = true };
    public FXEventConfig playerStep = new FXEventConfig(false, 0f, SoundId.Step);
    public FXEventConfig enemyStep = new FXEventConfig(false, 0f, SoundId.Step) { soundBus = SoundBus.Enemy };
    public FXEventConfig headThrow = new FXEventConfig(false, 0f, SoundId.HeadThrow);
    public FXEventConfig headMiss = new FXEventConfig(false, 0f, SoundId.HeadMiss);
    public FXEventConfig headBonk = new FXEventConfig(false, 0f, SoundId.HeadBonk);
    public FXEventConfig playerCaseEject = new FXEventConfig(false, 0f) { particleDirection = ParticleDirection.Fixed };

    public FXEventConfig Get(FXEvent e)
    {
        switch (e)
        {
            case FXEvent.EnemyHit: return enemyHit;
            case FXEvent.EnemyKilled: return enemyKilled;
            case FXEvent.PlayerHit: return playerHit;
            case FXEvent.PlayerDeath: return playerDeath;
            case FXEvent.Possession: return possession;
            case FXEvent.PlayerShoot: return playerShoot;
            case FXEvent.HeadExplode: return headExplode;
            case FXEvent.EnemyShoot: return enemyShoot;
            case FXEvent.PlayerStep: return playerStep;
            case FXEvent.EnemyStep: return enemyStep;
            case FXEvent.PlayerCaseEject: return playerCaseEject;
            case FXEvent.HeadThrow: return headThrow;
            case FXEvent.HeadMiss: return headMiss;
            case FXEvent.HeadBonk: return headBonk;
            default: return null;
        }
    }
}
