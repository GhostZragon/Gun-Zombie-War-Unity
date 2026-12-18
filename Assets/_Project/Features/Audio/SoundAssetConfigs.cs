using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundAssetConfigs", fileName = "SoundAssetConfigs")]
public class SoundAssetConfigs : ScriptableObject
{
    [SerializeField] private List<SoundAsset> soundAssets = new List<SoundAsset>();
    private Dictionary<SoundName, SoundAsset> lookup;

    public void Initialize()
    {
        lookup = new Dictionary<SoundName, SoundAsset>();
        foreach (var asset in soundAssets)
        {
            if (asset == null) continue;
            if (lookup.ContainsKey(asset.soundName))
            {
                Debug.LogError($"Duplicate SoundName: {asset.soundName}", asset);
                continue;
            }
            lookup.Add(asset.soundName, asset);
        }
    }

    private SoundAsset GetAsset(SoundName soundName)
    {
        if (lookup == null) Initialize();
        lookup.TryGetValue(soundName, out var asset);
        return asset;
    }

    public SoundAsset GetSound(SoundName soundName) => (int)soundName >= 0 ? GetAsset(soundName) : null;
    public SoundAsset GetMusic(SoundName soundName) => (int)soundName < 0 ? GetAsset(soundName) : null;

#if UNITY_EDITOR
    [ContextMenu("Load All Sound Assets")]
    public void LoadAllSoundAssets()
    {
        UnityEditor.Undo.RecordObject(this, "Load All Sound Assets");
        soundAssets.Clear();
        var guids = UnityEditor.AssetDatabase.FindAssets("t:SoundAsset", new[] { "Assets" });
        System.Array.Sort(guids, System.StringComparer.Ordinal);
        foreach (var guid in guids)
        {
            var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<SoundAsset>(path);
            if (asset != null) soundAssets.Add(asset);
        }
        Initialize();
        UnityEditor.EditorUtility.SetDirty(this);
    }

    private void OnValidate() => lookup = null;
#endif
}
