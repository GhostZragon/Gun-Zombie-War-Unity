using System;
using UnityEngine;
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "UI/ConfigUI", fileName = "ConfigUI")]
public sealed class ConfigUI : ScriptableObject
{
    [SerializeField] private UIViewBase[] prefabs = Array.Empty<UIViewBase>();

    [Serializable]
    public struct ResultText
    {
        public string title;
        [TextArea(2, 5)] public string message;
        public Color color;
    }

    [SerializeField] private ResultText victory;
    [SerializeField] private ResultText defeat;
    public ResultText Victory => victory;
    public ResultText Defeat => defeat;

    public T GetPrefab<T>() where T : UIViewBase
    {
        foreach (var prefab in prefabs)
        {
            if (prefab != null && prefab.GetType() == typeof(T))
                return (T)prefab;
        }

        throw new InvalidOperationException($"No prefab for {typeof(T).Name} in {name}.");
    }

#if UNITY_EDITOR
    [Sirenix.OdinInspector.Button("Refresh UI Prefabs")]
    [ContextMenu("Refresh UI Prefabs")]
    private void RefreshPrefabs()
    {
        var views = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path))
            .Where(root => root != null)
            .SelectMany(root => root.GetComponents<UIViewBase>())
            .Where(view => view != null && view.GetType() != typeof(UIViewBase))
            .GroupBy(view => view.GetType())
            .Select(group =>
            {
                var selected = group.FirstOrDefault(view => prefabs.Contains(view)) ?? group.First();
                if (group.Skip(1).Any())
                    Debug.LogWarning($"Multiple prefabs for {group.Key.Name}. Using {AssetDatabase.GetAssetPath(selected)}.", this);
                return selected;
            }).ToArray();

        if (prefabs.SequenceEqual(views))
            return;

        prefabs = views;
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssetIfDirty(this);
    }

    internal static void RefreshAll()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:ConfigUI", new[] { "Assets" }))
        {
            var config = AssetDatabase.LoadAssetAtPath<ConfigUI>(AssetDatabase.GUIDToAssetPath(guid));
            if (config != null)
                config.RefreshPrefabs();
        }
    }
#endif
}

#if UNITY_EDITOR
internal sealed class ConfigUIPostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] imported, string[] deleted,
        string[] moved, string[] movedFrom, bool didDomainReload)
    {
        if (!didDomainReload && !imported.Concat(deleted).Concat(moved).Concat(movedFrom)
                .Any(path => path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
            && !imported.Any(path => path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)
                && AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(ConfigUI)))
            return;

        EditorApplication.delayCall -= ConfigUI.RefreshAll;
        EditorApplication.delayCall += ConfigUI.RefreshAll;
    }
}
#endif
