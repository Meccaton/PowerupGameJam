using System.Collections.Generic;
using UnityEngine;

// plays SFX from pools of AudioSource components with randomized pitch
// one pool per (sound, bus) tuple... pool size is that sound's voice limit, and enemy
// sounds can't steal the player's voices
// partially based on older lucidaudio player
public class SFXPlayer : MonoBehaviour
{
    // instanced
    public static SFXPlayer Instance { get; private set; }

    private readonly Dictionary<(SoundId, SoundBus), List<AudioSource>> pools = new Dictionary<(SoundId, SoundBus), List<AudioSource>>();
    private readonly Dictionary<SoundId, int> lastClipIndex = new Dictionary<SoundId, int>();

    void Awake()
    {
        Instance = this;

        // preload audio clip
        FXSettings fx = FXSettings.Instance;
        // go through
        foreach (SoundId id in System.Enum.GetValues(typeof(SoundId)))
        {
            SoundSettings s = fx.GetSound(id);
            if (s == null || s.clips == null) continue;
            foreach (AudioClip clip in s.clips)
            {
                if (clip != null) clip.LoadAudioData();
            }
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Play(SoundId id, SoundBus bus)
    {
        FXSettings fx = FXSettings.Instance;
        SoundSettings s = fx.GetSound(id);
        if (s == null || !s.enabled) return;

        AudioClip clip = PickClip(id, s);
        if (clip == null) return;

        AudioSource voice = GetVoice(id, bus, s);
        // at the limit and set to drop new sounds
        if (voice == null) return;

        // bus mixer group has priority, otherwise the sound
        // // organize by bus
        var busGroup = fx.soundMix.Group(bus);
        voice.outputAudioMixerGroup = busGroup != null ? busGroup : s.mixerGroup;

        voice.clip = clip;
        voice.volume = s.volume * fx.soundMix.Volume(bus);
        // adjust pitch
        voice.pitch = 1f + Random.Range(-s.pitchVariance, s.pitchVariance);
        voice.Play();
    }

    // random from the list
    private AudioClip PickClip(SoundId id, SoundSettings s)
    {
        AudioClip[] clips = s.clips;
        if (clips == null || clips.Length == 0) return null;
        if (clips.Length == 1) return clips[0];

        int last = lastClipIndex.TryGetValue(id, out int l) ? l : -1;
        int index;
        if (s.avoidRepeat && last >= 0 && last < clips.Length)
        {
            // pick from other clips, n-1 shift past last one
            index = Random.Range(0, clips.Length - 1);
            if (index >= last) index++;
        }
        else
        {
            index = Random.Range(0, clips.Length);
        }

        lastClipIndex[id] = index;
        return clips[index];
    }

    private AudioSource GetVoice(SoundId id, SoundBus bus, SoundSettings s)
    {
        if (!pools.TryGetValue((id, bus), out List<AudioSource> voices)) {
            voices = new List<AudioSource>();
            pools[(id, bus)] = voices;
        }

        int max = Mathf.Max(1, s.maxVoices);

        // grow the pool up to the limit
        while (voices.Count < max)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            voices.Add(src);
        }

        // avoid playing voice that is already playing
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
