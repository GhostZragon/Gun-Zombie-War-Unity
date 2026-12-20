using UnityEngine;

public static class SafeAreaGridCalculator
{
    public static SafeAreaGridData CalculateGridData(
        Vector2 safeAreaSize,
        int columnCount,
        int itemCount,
        Vector2 itemReferenceSize,
        Vector2 spacing,
        Vector2 padding)
    {
        int validColumnCount = Mathf.Max(1, columnCount);
        int validItemCount = Mathf.Max(1, itemCount);
        int rowCount = Mathf.CeilToInt(validItemCount / (float)validColumnCount);

        float aspectRatio = getAspectRatio(itemReferenceSize);
        Vector2 availableSize = getAvailableSize(safeAreaSize, validColumnCount, rowCount, spacing, padding);

        float maxCellWidthByColumns = availableSize.x / validColumnCount;
        float maxCellHeightByRows = availableSize.y / rowCount;
        float maxCellWidthByRows = maxCellHeightByRows * aspectRatio;

        float resolvedCellWidth = Mathf.Max(1f, Mathf.Min(maxCellWidthByColumns, maxCellWidthByRows));
        float resolvedCellHeight = Mathf.Max(1f, resolvedCellWidth / aspectRatio);

        return new SafeAreaGridData(validColumnCount, rowCount, new Vector2(resolvedCellWidth, resolvedCellHeight));
    }

    private static Vector2 getAvailableSize(Vector2 safeAreaSize, int columnCount, int rowCount, Vector2 spacing, Vector2 padding)
    {
        float width = safeAreaSize.x - (padding.x * 2f) - (spacing.x * Mathf.Max(0, columnCount - 1));
        float height = safeAreaSize.y - (padding.y * 2f) - (spacing.y * Mathf.Max(0, rowCount - 1));

        return new Vector2(Mathf.Max(1f, width), Mathf.Max(1f, height));
    }

    private static float getAspectRatio(Vector2 itemReferenceSize)
    {
        if (itemReferenceSize.x <= 0f || itemReferenceSize.y <= 0f)
        {
            return 1f;
        }

        return itemReferenceSize.x / itemReferenceSize.y;
    }
}

public readonly struct SafeAreaGridData
{
    public SafeAreaGridData(int columnCount, int rowCount, Vector2 cellSize)
    {
        ColumnCount = columnCount;
        RowCount = rowCount;
        CellSize = cellSize;
    }

    public int ColumnCount { get; }
    public int RowCount { get; }
    public Vector2 CellSize { get; }
}
