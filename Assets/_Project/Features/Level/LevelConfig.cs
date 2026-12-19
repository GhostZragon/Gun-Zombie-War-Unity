using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Level/Level Config", fileName = "LevelConfig")]
public sealed class LevelConfig : ScriptableObject
{
    [SerializeField] private string[] scenePaths = Array.Empty<string>();

    public int LevelCount => scenePaths.Length;

    public string GetScenePath(int index)
    {
        if (index < 0 || index >= LevelCount)
            throw new ArgumentOutOfRangeException(nameof(index), index, $"{name} contains {LevelCount} levels.");

        return scenePaths[index];
    }
}
