using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundAsset", fileName = "SoundAsset")]
public class SoundAsset : ScriptableObject
{
    public SoundName soundName;
    public AudioClip clip;
    public bool isUsingClips;
    public AudioClip[] clips = new AudioClip[0];
    [Range(0f, 1f)] public float volume = 1f;
    [Min(0f), Tooltip("Seconds to wait before playback. Zero plays immediately.")]
    public float delay;
    [Min(0f), Tooltip("Seconds to skip into the sound effect clip.")]
    public float startTime;

    [Header("Spatial audio")]
    [Range(0, 1)] public float spatialBlend = 1f;
    [Min(0.01f)] public float minDistance = 1f;
    [Min(0.01f)] public float maxDistance = 30f;
    public AudioRolloffMode rolloffMode = AudioRolloffMode.Linear;
    [Range(0, 360)] public float spread;
    [Range(0, 256)] public int priority = 128;
    public Vector2 pitchRange = Vector2.one;

    public AudioClip GetAudioClip()
    {
        if (isUsingClips && clips != null && clips.Length > 0)
        {
            int count = 0;
            foreach (var candidate in clips)
                if (candidate != null) count++;
            if (count > 0)
            {
                int index = Random.Range(0, count);
                foreach (var candidate in clips)
                    if (candidate != null && index-- == 0) return candidate;
            }
        }
        return clip;
    }

    public bool IsContainAudioClips()
    {
        if (clip != null) return true;
        if (isUsingClips && clips != null)
            foreach (var candidate in clips)
                if (candidate != null) return true;
        return false;
    }
}
