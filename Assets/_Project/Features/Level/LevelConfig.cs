using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Level/Level Config", fileName = "LevelConfig")]
public sealed class LevelConfig : ScriptableObject
{
    [SerializeField] private GameObject[] levels = Array.Empty<GameObject>();

    public int LevelCount => levels.Length;

    public LevelService GetLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
            throw new ArgumentOutOfRangeException(nameof(index), index,
                $"{name} contains {levels.Length} levels. Indices start at 0.");

        var prefab = levels[index];
        if (!prefab || !prefab.TryGetComponent<LevelService>(out var service))
            throw new InvalidOperationException($"{name} [{index}] requires a prefab with LevelService on its root.");

        return service;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] && !levels[i].TryGetComponent<LevelService>(out _))
                Debug.LogError($"{name} [{i}] is missing LevelService on the prefab root.", this);
        }
    }
#endif
}
