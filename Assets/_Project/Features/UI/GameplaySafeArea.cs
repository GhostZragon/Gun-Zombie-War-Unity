using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class GameplaySafeArea : MonoBehaviour
{
    private RectTransform panel;
    private Rect lastSafeArea;
    private Vector2Int lastResolution;

    private void OnEnable()
    {
        panel = (RectTransform)transform;
        lastResolution = default;
        LateUpdate();
    }

    private void LateUpdate()
    {
        var resolution = new Vector2Int(Screen.width, Screen.height);
        Rect safe = Screen.safeArea;
        if (resolution == lastResolution && safe == lastSafeArea)
            return;

        if (resolution.x <= 0 || resolution.y <= 0 || safe.width <= 0 || safe.height <= 0)
            return;

        lastResolution = resolution;
        lastSafeArea = safe;
        panel.anchorMin = new Vector2(safe.xMin / resolution.x, safe.yMin / resolution.y);
        panel.anchorMax = new Vector2(safe.xMax / resolution.x, safe.yMax / resolution.y);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
    }
}
