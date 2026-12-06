using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

// Every gameplay moment that can trigger FX.
// Needs value in enum here here and  matching field in FXEventTable (+ a case in Get)
// FX.Play(FXEvent.YourEvent, target).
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
}

// enum for sounds an event can play... this might be too limiting
// need to add value here and a soundsettings field in the FXSettings, and a new case in GetSound
public enum SoundId
{
    None = 0,
    Hit = 1,   // values match the old "hitSound" checkbox (0/1) so existing settings carry over
    Shoot = 2,
    HeadSwap = 3,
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

    [Tooltip("Kill switch for every effect.")]
    public bool masterEnabled = true;

    [Header("Effect modules")]
    public HitFlashSettings hitFlash = new HitFlashSettings();
    public ScreenShakeSettings screenShake = new ScreenShakeSettings();
    public SoundSettings hitSound = new SoundSettings();
    public SoundSettings shootSound = new SoundSettings { volume = 0.6f, maxVoices = 6 };
    public SoundSettings headSwapSound = new SoundSettings { volume = 0.9f, maxVoices = 2 };
    public SoundMixSettings soundMix = new SoundMixSettings();
    public HitstopSettings hitstop = new HitstopSettings();
    public CameraKickSettings cameraKick = new CameraKickSettings();
    public ParticleSettings particles = new ParticleSettings();

    [Header("Events -> effects")]
    public FXEventTable events = new FXEventTable();

    public SoundSettings GetSound(SoundId id)
    {
        switch (id)
        {
            case SoundId.Hit: return hitSound;
            case SoundId.Shoot: return shootSound;
            case SoundId.HeadSwap: return headSwapSound;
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
[Serializable]
public class HitFlashSettings
{
    public bool enabled = true;
    [Tooltip("How many rendered frames the sprite stays flashed.")]
    [Range(1, 10)] public int frames = 2;
    public Color color = Color.white;
}

[Serializable]
public class ScreenShakeSettings
{
    public bool enabled = true;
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
public class SoundSettings
{
    public bool enabled = true;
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
public class HitstopSettings
{
    public bool enabled = true;
    [Tooltip("Time scale during stop")]
    [Range(0f, 1f)] public float timeScale = 0f;
    [Tooltip("Max limit in seconds on any single stop")]
    [Range(0f, 0.5f)] public float maxDuration = 0.2f;
}

[Serializable]
public class CameraKickSettings
{
    public bool enabled = true;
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
public class ParticleSettings
{
    public bool enabled = true;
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
    public FXEventConfig playerHit = new FXEventConfig(true, 0.4f, SoundId.Hit, 0.08f, 0.3f);
    public FXEventConfig playerDeath = new FXEventConfig(false, 1f, SoundId.None, 0.2f, 0.4f);
    public FXEventConfig possession = new FXEventConfig(false, 0.5f, SoundId.HeadSwap, 0.05f);
    public FXEventConfig playerShoot = new FXEventConfig(false, 0f, SoundId.Shoot, 0f, -0.08f);
    public FXEventConfig headExplode = new FXEventConfig(false, 0.35f, SoundId.Hit, 0.06f);
    public FXEventConfig enemyShoot = new FXEventConfig(false, 0f, SoundId.Shoot) { soundBus = SoundBus.Enemy };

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
            default: return null;
        }
    }
}
