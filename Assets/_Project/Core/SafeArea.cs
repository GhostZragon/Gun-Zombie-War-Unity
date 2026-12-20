using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class SafeArea : MonoBehaviour
{
    [SerializeField, FoldoutGroup("REFERENCES")] private RectTransform safeAreaRectTransform;

    [SerializeField, FoldoutGroup("CONFIG")] private Vector2 padding = new Vector2(24f, 24f);
    [SerializeField, FoldoutGroup("CONFIG")] private Vector2 spacing = new Vector2(12f, 12f);
    [SerializeField, FoldoutGroup("CONFIG")] private bool autoUseCurrentRectTransform = true;

    public RectTransform SafeAreaRectTransform => safeAreaRectTransform;
    public Vector2 Padding => padding;
    public Vector2 Spacing => spacing;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AssignSafeAreaRectTransformIfNeeded();
    }
#endif

    [Button, FoldoutGroup("ACTIONS")]
    public void AssignSafeAreaRectTransformIfNeeded()
    {
        if (!autoUseCurrentRectTransform)
        {
            return;
        }

        if (safeAreaRectTransform != null)
        {
            return;
        }

        safeAreaRectTransform = transform as RectTransform;
    }

    public bool TryApplyGridLayout(GridLayoutGroup targetGridLayout, int columnCount, int itemCount, Vector2 itemReferenceSize, Vector2 spacingValue)
    {
        if (targetGridLayout == null)
        {
            return false;
        }

        if (safeAreaRectTransform == null)
        {
            return false;
        }

        SafeAreaGridData gridData = SafeAreaGridCalculator.CalculateGridData(
            safeAreaRectTransform.rect.size,
            Mathf.Max(1, columnCount),
            Mathf.Max(1, itemCount),
            itemReferenceSize,
            spacingValue,
            padding);

        targetGridLayout.cellSize = gridData.CellSize;
        targetGridLayout.spacing = spacingValue;
        targetGridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        targetGridLayout.constraintCount = gridData.ColumnCount;
        targetGridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
        targetGridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
        targetGridLayout.childAlignment = TextAnchor.UpperCenter;

        return true;
    }
}