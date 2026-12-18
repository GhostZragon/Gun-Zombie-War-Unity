using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoSingleton<AudioController>
{
    [SerializeField] private SoundAssetConfigs assets;
    [SerializeField] private int maxSoundSources = 10;
    [SerializeField, Tooltip("Enable detailed audio playback logs in the Console.")]
    private bool enableDebugLogs;

    private void LogDebug(string message)
    {
        if (enableDebugLogs)
            Debug.Log($"[AudioController] {message}", this);
    }

    private List<AudioSource> soundSources = new List<AudioSource>();
    private Dictionary<SoundName, float> soundCooldowns = new Dictionary<SoundName, float>();
    private float soundCooldownDuration = 0.1f;

    [HideInInspector] public bool IsMuteSound;
    [HideInInspector] public bool IsMuteMusic;

    public bool IsSoundEnabled => !IsMuteSound;
    public bool IsMusicEnabled => !IsMuteMusic;

    private readonly List<AudioSource> spatialSources = new List<AudioSource>();
    private int nextSpatialSource;
    private AudioSource musicSource;
    private AudioSource resultSource;
    private const string SETTING_MUTEMUSIC_KEY = "settingMuteMusic";
    private const string SETTING_MUTESOUND_KEY = "settingMuteSound";
    private float musicVolume;

    protected override bool PersistAcrossScenes => true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
            new GameObject(nameof(AudioController)).AddComponent<AudioController>();
    }

    protected override void OnSingletonAwake()
    {
        if (assets == null) assets = Resources.Load<SoundAssetConfigs>("SoundAssetConfigs");
        if (musicSource != null) return;
        if (assets != null) assets.Initialize();

        musicSource = CreateSource("Music Source", true);
        for (int i = 0; i < Mathf.Max(1, maxSoundSources); i++)
        {
            soundSources.Add(CreateSource("Sound Source " + i, false));
        }

        LoadSetting();
    }

    private AudioSource CreateSource(string name, bool loop)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);
        AudioSource src = obj.AddComponent<AudioSource>();
        src.loop = loop;
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        return src;
    }

    private void LoadSetting()
    {
        IsMuteMusic = PlayerPrefs.GetInt(SETTING_MUTEMUSIC_KEY) != 0;
        IsMuteSound = PlayerPrefs.GetInt(SETTING_MUTESOUND_KEY) != 0;
        LogDebug($"Initialized: soundMuted={IsMuteSound}, musicMuted={IsMuteMusic}, sources={soundSources.Count}, config={(assets != null ? assets.name : "missing")}.");
        ApplyMusicSetting();
        ApplySoundSetting();
    }

    private void ApplyMusicSetting()
    {
        musicSource.volume = IsMuteMusic ? 0f : musicVolume;

        if (!IsMuteMusic && musicSource.clip != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    private void ApplySoundSetting()
    {
        if (resultSource) resultSource.mute = IsMuteSound;
        foreach (var src in soundSources)
            src.mute = IsMuteSound;
        foreach (var src in spatialSources)
            src.mute = IsMuteSound;
    }

    public void SetSoundEnabled(bool isEnabled)
    {
        IsMuteSound = !isEnabled;
        PlayerPrefs.SetInt(SETTING_MUTESOUND_KEY, IsMuteSound ? 1 : 0);

        ApplySoundSetting();
    }

    public void SetMusicEnabled(bool isEnabled)
    {
        IsMuteMusic = !isEnabled;
        PlayerPrefs.SetInt(SETTING_MUTEMUSIC_KEY, IsMuteMusic ? 1 : 0);

        ApplyMusicSetting();
    }

    public void ToggleSound() => SetSoundEnabled(IsMuteSound);

    public void ToggleMusic() => SetMusicEnabled(IsMuteMusic);

    public void PlayMusic(SoundName soundName)
    {
        LogDebug($"PlayMusic requested: {soundName}.");
        if (assets == null || musicSource == null)
        {
            Debug.LogError("[AudioController] Music cannot play because the controller is not configured.", this);
            return;
        }

        SoundAsset musicAsset = assets.GetMusic(soundName);
        AudioClip clip = musicAsset != null ? musicAsset.GetAudioClip() : null;
        if (clip == null)
        {
            Debug.LogWarning($"[AudioController] Music clip is missing for {soundName}.", this);
            return;
        }
        PlayMusic(clip, musicAsset.volume, false, musicAsset.delay);
    }


    public void PlayMusic(AudioClip clip, float volume = 1f, bool restartIfSameClip = false)
        => PlayMusic(clip, volume, restartIfSameClip, 0f);

    private void PlayMusic(AudioClip clip, float volume, bool restartIfSameClip, float delay)
    {
        LogDebug($"PlayMusic requested: clip={(clip != null ? clip.name : "null")}, volume={volume}.");
        if (musicSource == null || clip == null || !TryLoadAudioClip(clip, clip.name))
        {
            return;
        }

        if (!restartIfSameClip && musicSource.isPlaying && musicSource.clip == clip)
        {
            musicVolume = Mathf.Clamp01(volume);
            musicSource.volume = IsMuteMusic ? 0f : musicVolume;
            return;
        }

        if (musicSource.isPlaying) musicSource.Stop();

        musicSource.clip = clip;
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = IsMuteMusic ? 0f : musicVolume;

        if (delay > 0f) musicSource.PlayDelayed(delay);
        else musicSource.Play();
        LogDebug($"Music playback requested: clip={clip.name}, volume={musicSource.volume}, isPlaying={musicSource.isPlaying}.");
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
    }

    private float nextEnemyStepTime;

    public void PlayEnemyFootstep(Vector3 position)
    {
        // Limit the entire crowd so footsteps cannot drown out combat.
        if (Time.unscaledTime < nextEnemyStepTime || IsMuteSound) return;
        nextEnemyStepTime = Time.unscaledTime + 0.18f;
        PlaySound3D(SoundName.EnemyFootstep, position);
    }

    public void PlaySound3D(SoundName soundName, Vector3 position)
    {
        if (IsMuteSound || !assets) return;
        var asset = assets.GetSound(soundName);
        if (!asset)
        {
            Debug.LogWarning($"Missing sound configuration for {soundName}.", this);
            return;
        }

        PlaySound3D(asset, position);
    }

    public void PlaySound3D(SoundAsset asset, Vector3 position)
    {
        if (IsMuteSound || !asset || !asset.IsContainAudioClips()) return;

        var source = spatialSources.Find(candidate => !candidate.isPlaying);
        if (!source && spatialSources.Count < Mathf.Max(1, maxSoundSources))
        {
            source = CreateSource($"3D Sound Source {spatialSources.Count}", false);
            spatialSources.Add(source);
        }
        if (!source)
        {
            source = spatialSources[nextSpatialSource];
            nextSpatialSource = (nextSpatialSource + 1) % spatialSources.Count;
            source.Stop();
        }

        source.transform.position = position;
        source.spatialBlend = asset.spatialBlend;
        source.rolloffMode = asset.rolloffMode;
        source.minDistance = asset.minDistance;
        source.maxDistance = Mathf.Max(asset.minDistance, asset.maxDistance);
        source.priority = asset.priority;
        source.spread = asset.spread;
        source.dopplerLevel = 0f;
        source.pitch = UnityEngine.Random.Range(asset.pitchRange.x, asset.pitchRange.y);
        PlaySoundAsset(source, asset);
    }

    public void PlayResultSound(SoundName soundName)
    {
        StopResultSound();
        if (IsMuteSound || !assets) return;
        var asset = assets.GetSound(soundName);
        if (!asset || !asset.IsContainAudioClips()) return;
        if (!resultSource) resultSource = CreateSource("Result Sound", false);
        PlaySoundAsset(resultSource, asset);
    }

    public void StopResultSound()
    {
        if (resultSource) resultSource.Stop();
    }

    public void PlaySound(SoundName soundName)
    {
        LogDebug($"PlaySound requested: {soundName}, muted={IsMuteSound}.");
        if (assets == null || soundSources.Count == 0)
        {
            Debug.LogError("[AudioController] Sound cannot play because the controller is not configured.", this);
            return;
        }

        var soundAsset = assets.GetSound(soundName);
        if (soundAsset == null)
        {
            Debug.LogWarning($"[AudioController] Sound clip is missing for {soundName}. Check SoundAssetConfigs.", this);
            return;
        }

        if (!soundAsset.IsContainAudioClips()) return;

        // Cooldown check
        if (soundCooldowns.TryGetValue(soundName, out float lastTime))
        {
            if (Time.unscaledTime - lastTime < soundCooldownDuration)
            {
                LogDebug($"Skipped {soundName}: cooldown ({soundCooldownDuration}s).");
                return;
            }
        }

        soundCooldowns[soundName] = Time.unscaledTime;

        foreach (var source in soundSources)
        {
            if (!source.isPlaying)
            {
                PlaySoundAsset(source, soundAsset);
                return;
            }
        }

        LogDebug($"All sound sources busy; reusing {soundSources[0].name} for {soundName}.");
        PlaySoundAsset(soundSources[0], soundAsset);
    }

    private void PlaySoundAsset(AudioSource source, SoundAsset soundAsset)
    {
        AudioClip audioClip = soundAsset.GetAudioClip();
        if (audioClip == null || !TryLoadAudioClip(audioClip, soundAsset.soundName.ToString()))
        {
            LogDebug($"Skipped {soundAsset.soundName}: clip is null or audio data failed to load.");
            return;
        }


        float startTime = Mathf.Clamp(
            soundAsset.startTime,
            0f,
            Mathf.Max(0f, audioClip.length - 0.01f));

        if (startTime <= 0f && soundAsset.delay <= 0f)
        {
            source.volume = 1f;
            source.PlayOneShot(audioClip, soundAsset.volume);
            LogDebug($"Sound started: {soundAsset.soundName}, clip={audioClip.name}, source={source.name}, volume={soundAsset.volume}, isPlaying={source.isPlaying}, listenerVolume={AudioListener.volume}, listenerPaused={AudioListener.pause}.");
            return;
        }

        source.clip = audioClip;
        source.time = startTime;
        source.volume = soundAsset.volume;
        if (soundAsset.delay > 0f) source.PlayDelayed(soundAsset.delay);
        else source.Play();
        LogDebug($"Sound playback requested: {soundAsset.soundName}, clip={audioClip.name}, source={source.name}, startTime={startTime}, volume={source.volume}, isPlaying={source.isPlaying}, listenerVolume={AudioListener.volume}, listenerPaused={AudioListener.pause}.");
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        LogDebug($"PlaySound requested: clip={(clip != null ? clip.name : "null")}, volume={volume}, muted={IsMuteSound}.");
        if (soundSources.Count == 0 || clip == null || !TryLoadAudioClip(clip, clip.name))
        {
            return;
        }

        float vol = Mathf.Clamp01(volume);

        // Find available AudioSource
        foreach (var source in soundSources)
        {
            if (!source.isPlaying)
            {

                source.volume = 1f;
                source.PlayOneShot(clip, vol);
                LogDebug($"Sound started: clip={clip.name}, source={source.name}, volume={vol}, isPlaying={source.isPlaying}.");
                return;
            }
        }

        // All busy? Play on first source (optional)
        {

            soundSources[0].volume = 1f;
            soundSources[0].PlayOneShot(clip, vol);
            LogDebug($"Sound started on busy source: clip={clip.name}, source={soundSources[0].name}, volume={vol}.");
        }
    }

    public async UniTaskVoid PlaySound(SoundName soundName, float delayTime)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0f, delayTime)), ignoreTimeScale: true, cancellationToken: this.GetCancellationTokenOnDestroy());
        PlaySound(soundName);
    }

    private bool TryLoadAudioClip(AudioClip clip, string context)
    {
        LogDebug($"Audio data: clip={clip.name}, context={context}, loadState={clip.loadState}.");
        if (clip.loadState == AudioDataLoadState.Loaded
            || clip.loadState == AudioDataLoadState.Loading)
        {
            return true;
        }

        bool isLoadStarted = clip.LoadAudioData();
        if (!isLoadStarted || clip.loadState == AudioDataLoadState.Failed)
        {
            Debug.LogError($"[AudioController] Failed to load audio clip '{clip.name}' for {context}.", clip);
            return false;
        }

        return true;
    }
}
