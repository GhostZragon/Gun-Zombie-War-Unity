using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundAsset", fileName = "SoundAsset")]
public class SoundAsset : ScriptableObject
{
    public SoundName soundName;
    public AudioClip clip;
    public bool isUsingClips;
    public AudioClip[] clips = new AudioClip[0];
    [Range(0f, 1f)] public float volume = 1f;
    [Min(0f)] public float startTime;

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
