using System.Collections.Generic;
using UnityEngine;

// plays SFX from small pool of AudioSource components with randomized pitch
// pool size is voice limit
// partially based on older lucidaudio player
public class SFXPlayer : MonoBehaviour
{
    // instanced
    public static SFXPlayer Instance { get; private set; }

    private readonly List<AudioSource> voices = new List<AudioSource>();

    void Awake()
    {
        Instance = this;

        // preload audio clip
        AudioClip clip = FXSettings.Instance.hitSound.clip;
        if (clip != null) clip.LoadAudioData();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PlayHit()
    {
        HitSoundSettings s = FXSettings.Instance.hitSound;
        if (s.clip == null) return;

        AudioSource voice = GetVoice(s);
        // at the limit and set to drop new sounds
        if (voice == null) return;

        voice.clip = s.clip;
        voice.outputAudioMixerGroup = s.mixerGroup;
        voice.volume = s.volume;
        // adjust pitch
        voice.pitch = 1f + Random.Range(-s.pitchVariance, s.pitchVariance);
        voice.Play();
    }

    private AudioSource GetVoice(HitSoundSettings s)
    {
        int max = Mathf.Max(1, s.maxVoices);

        // Grow the pool lazily up to the limit.
        while (voices.Count < max)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f; // 2D
            voices.Add(src);
        }


        // Prefer a voice that isn't playing. Only the first `max` voices count,
        // so lowering maxVoices at runtime takes effect immediately.
        AudioSource oldest = null;
        // find oldest voice playing
        for (int i = 0; i < max; i++)
        {
            AudioSource v = voices[i];
            if (!v.isPlaying) return v;
            if (oldest == null || v.time > oldest.time) oldest = v;
        }

        return s.whenFull == VoiceLimitMode.StealOldest ? oldest : null;
    }
}
