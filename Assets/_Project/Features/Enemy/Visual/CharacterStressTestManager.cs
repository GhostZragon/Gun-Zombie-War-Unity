using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class CharacterStressTestManager : MonoBehaviour
{
    [SerializeField] private GameObject characterPrefab;
    [SerializeField, Min(0)] private int characterCount = 1000;
    [SerializeField, Min(1)] private int columns = 32;
    [SerializeField] private Vector2 spacing = new Vector2(2f, 2f);
    [SerializeField, Min(1)] private int spawnsPerFrame = 50;
    [SerializeField, Range(0f, 180f)] private float maxYawOffset = 15f;
    [SerializeField] private int seed = 12345;
    [SerializeField] private bool shouldRunOnEnable = true;

    private readonly List<CharacterWalkPlayer> characters = new();
    private Coroutine spawnRoutine;

    private void OnEnable()
    {
        if (shouldRunOnEnable)
        {
            SpawnCharacters();
        }
    }

    private void OnDisable()
    {
        ClearCharacters();
    }

    [ContextMenu("Spawn Characters")]
    public void SpawnCharacters()
    {
        if (!Application.isPlaying || !isActiveAndEnabled)
        {
            return;
        }

        if (characterPrefab == null)
        {
            Debug.LogWarning("Assign a character prefab before starting the stress test.", this);
            return;
        }

        ClearCharacters();

        var count = Mathf.Max(0, characterCount);
        if (count > 0)
        {
            spawnRoutine = StartCoroutine(SpawnInBatches(count));
        }
    }

    [ContextMenu("Clear Characters")]
    public void ClearCharacters()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }

        foreach (var character in characters)
        {
            if (character != null)
            {
                character.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator SpawnInBatches(int count)
    {
        var columnCount = Mathf.Clamp(columns, 1, count);
        var cellSpacing = Vector2.Max(spacing, Vector2.one * 0.01f);
        var batchSize = Mathf.Max(1, spawnsPerFrame);
        var yawLimit = Mathf.Clamp(maxYawOffset, 0f, 180f);
        var random = new System.Random(seed);

        for (var index = 0; index < count; index++)
        {
            if (index % batchSize == 0)
            {
                yield return null;
            }

            var character = GetOrCreateCharacter(index);
            character.transform.localPosition =
                CharacterTestGrid.GetPosition(index, count, columnCount, cellSpacing);
            var yaw = Mathf.Lerp(-yawLimit, yawLimit, (float)random.NextDouble());
            character.transform.localRotation = characterPrefab.transform.localRotation * Quaternion.Euler(0f, yaw, 0f);
            character.gameObject.SetActive(true);
            character.PlayWalk((float)random.NextDouble());
        }

        spawnRoutine = null;
    }

    private CharacterWalkPlayer GetOrCreateCharacter(int index)
    {
        if (index < characters.Count && characters[index] != null)
        {
            return characters[index];
        }

        var instance = Instantiate(characterPrefab, transform, false);
        if (!instance.TryGetComponent<CharacterWalkPlayer>(out var character))
        {
            character = instance.AddComponent<CharacterWalkPlayer>();
        }

        if (index == characters.Count)
        {
            characters.Add(character);
        }
        else
        {
            characters[index] = character;
        }

        return character;
    }
}
