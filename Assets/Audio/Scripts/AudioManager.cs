using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] AudioMixer mixer;
    [SerializeField] AudioMixerGroup sfxGroup;
    [SerializeField] AudioMixerGroup musicGroup;

    [Header("Settings")]
    [SerializeField] int poolSize = 12;

    [Header("Music")]
    [SerializeField] AudioClip baseMusic;
    [SerializeField] AudioClip[] minesMusic;

    AudioSource[] pool;
    AudioSource musicSource;
    int next;
    readonly Dictionary<SoundData, float> lastPlayed = new Dictionary<SoundData, float>();

    struct RampState
    {
        public int step;
        public float lastTime;
    }

    readonly Dictionary<SoundData, RampState> ramps = new Dictionary<SoundData, RampState>();

    // Music playlist state
    AudioClip[] basePlaylist;
    AudioClip[] playlist;
    int playlistIndex;
    bool musicStopped;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // SFX pool
        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].outputAudioMixerGroup = sfxGroup;
            pool[i].playOnAwake = false;
        }

        // Music source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.outputAudioMixerGroup = musicGroup;
        musicSource.playOnAwake = false;

        // Stored once so repeat calls to PlayBaseMusic are recognised
        basePlaylist = new[] { baseMusic };
    }

    void Update()
    {
        UpdateMusic();
    }

    // ---------- SFX (called by direct calls AND by SoundOnEvent) ----------

    public void Play(SoundData sound) => Play(sound, 1f);

    public void Play(SoundData sound, float pitchMultiplier)
    {
        if (sound == null || sound.clips == null || sound.clips.Length == 0) return;

        float now = Time.unscaledTime;

        if (lastPlayed.TryGetValue(sound, out float t) && now - t < sound.cooldown)
            return;
        lastPlayed[sound] = now;

        float pitch = Random.Range(sound.pitchRange.x, sound.pitchRange.y) * pitchMultiplier;

        if (sound.rampPitch)
        {
            ramps.TryGetValue(sound, out RampState state);

            // continue the chain if the last play was recent, otherwise restart
            if (state.lastTime > 0f && now - state.lastTime <= sound.rampResetTime)
                state.step = Mathf.Min(state.step + 1, sound.rampMaxSteps);
            else
                state.step = 0;

            state.lastTime = now;
            ramps[sound] = state;

            // semitones to pitch multiplier
            pitch *= Mathf.Pow(2f, (state.step * sound.rampSemitones) / 12f);
        }

        AudioSource src = pool[next];
        next = (next + 1) % pool.Length;

        src.clip = sound.clips[Random.Range(0, sound.clips.Length)];
        src.volume = sound.volume;
        src.pitch = Mathf.Clamp(pitch, 0.1f, 3f); // Unity's practical limits
        src.Play();
    }

    // ---------- Music ----------

    public void PlayBaseMusic() => PlayPlaylist(basePlaylist);
    public void PlayMinesMusic() => PlayPlaylist(minesMusic);

    public void PlayPlaylist(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        if (playlist == clips && !musicStopped) return; // already on this playlist

        playlist = clips;
        musicStopped = false;
        playlistIndex = Random.Range(0, clips.Length);
        musicSource.loop = clips.Length == 1; // single track loops itself
        musicSource.clip = clips[playlistIndex];
        musicSource.Play();
    }

    void UpdateMusic()
    {
        if (musicStopped || playlist == null || playlist.Length < 2) return;

        if (!musicSource.isPlaying)
        {
            playlistIndex = (playlistIndex + 1) % playlist.Length;
            musicSource.clip = playlist[playlistIndex];
            musicSource.Play();
        }
    }

    // Plays a single clip on loop, outside the playlist system
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return; // already playing

        playlist = null;
        musicStopped = false;
        musicSource.loop = true;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicStopped = true;
        musicSource.Stop();
    }

    // ---------- Volume (for your settings sliders, value 0.0001 to 1) ----------

    public void SetMasterVolume(float v) => SetVolume("MasterVolume", v);
    public void SetMusicVolume(float v) => SetVolume("MusicVolume", v);
    public void SetSfxVolume(float v) => SetVolume("SfxVolume", v);

    void SetVolume(string param, float v)
    {
        // sliders are linear, mixer uses decibels
        mixer.SetFloat(param, Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f);
    }
}