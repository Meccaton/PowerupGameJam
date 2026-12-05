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
    private int lastClipIndex = -1;

    void Awake()
    {
        Instance = this;

        // preload audio clip
        foreach (AudioClip clip in FXSettings.Instance.hitSound.clips)
        {
            if (clip != null) clip.LoadAudioData();
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PlayHit()
    {
        HitSoundSettings s = FXSettings.Instance.hitSound;
        AudioClip clip = PickClip(s);
        if (clip == null) return;

        AudioSource voice = GetVoice(s);
        // at the limit and set to drop new sounds
        if (voice == null) return;

        voice.clip = clip;
        voice.outputAudioMixerGroup = s.mixerGroup;
        voice.volume = s.volume;
        // adjust pitch
        voice.pitch = 1f + Random.Range(-s.pitchVariance, s.pitchVariance);
        voice.Play();
    }

    // random from the list
    //
    private AudioClip PickClip(HitSoundSettings s) {
        AudioClip[] clips = s.clips;
        if (clips == null || clips.Length == 0) return null;
        if (clips.Length == 1) return clips[0];

        int index;
        if (s.avoidRepeat && lastClipIndex >= 0 && lastClipIndex < clips.Length)
        {
            // pick from other clips, n-1 shift past last one
            index = Random.Range(0, clips.Length - 1);
            if (index >= lastClipIndex) index++;
        }
        else
        {
            index = Random.Range(0, clips.Length);
        }

        lastClipIndex = index;
        return clips[index];
    }

    private AudioSource GetVoice(HitSoundSettings s)
    {
        int max = Mathf.Max(1, s.maxVoices);


        // go through voices
        while (voices.Count < max)
        {
            // add voice to pool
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
