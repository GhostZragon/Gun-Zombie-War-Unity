using UnityEditor;
using UnityEngine;

public static class SOUltis
{

#if UNITY_EDITOR
    public static void RenameAsset(ScriptableObject so,string prefix, string name)
    {
        if (so == null) return;

        var assetPath = AssetDatabase.GetAssetPath(so);

        if (string.IsNullOrEmpty(assetPath)) return;

        var directory = System.IO.Path.GetDirectoryName(assetPath);
        var currentName = System.IO.Path.GetFileNameWithoutExtension(assetPath);

        var baseName = $"{prefix}_{name}";
        var newName = baseName;

        int index = 1;

        while (true)
        {
            var newPath = $"{directory}/{newName}.asset";
            var existingAsset = AssetDatabase.LoadMainAssetAtPath(newPath);

            if (existingAsset == null || existingAsset == so)
                break;

            newName = index == 1
                ? $"{baseName}_Duplicate"
                : $"{baseName}_Duplicate_{index}";

            index++;
        }

        if (currentName == newName) return;

        var error = AssetDatabase.RenameAsset(assetPath, newName);

        if (!string.IsNullOrEmpty(error))
            Debug.LogWarning(error, so);
    }
#endif
}
