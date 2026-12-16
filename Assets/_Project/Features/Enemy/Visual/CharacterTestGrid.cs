using UnityEngine;

internal static class CharacterTestGrid
{
    public static Vector3 GetPosition(int index, int count, int columns, Vector2 spacing)
    {
        var row = index / columns;
        var column = index % columns;
        var rows = (count - 1) / columns + 1;

        return new Vector3(
            (column - (columns - 1) * 0.5f) * spacing.x,
            0f,
            (row - (rows - 1) * 0.5f) * spacing.y);
    }
}
