using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[AddComponentMenu("UI/Screen Safe Area")]
public sealed class GameplaySafeArea : MonoBehaviour
{
    private RectTransform panel;
    private RectTransform parentRect;
    private CanvasScaler scaler;
    private Rect lastSafeArea;
    private Vector2 lastScreenSize;
    private Vector2 lastParentSize;
    private Vector2 lastReferenceSize;

    private void OnEnable()
    {
        panel = (RectTransform)transform;
        parentRect = panel.parent as RectTransform;
        scaler = GetComponentInParent<CanvasScaler>();
        lastScreenSize = Vector2.zero;
        Refresh();
    }

    private void LateUpdate() => Refresh();

    private void Refresh()
    {
        if (!parentRect || !scaler)
            return;

        var screenSize = new Vector2(Screen.width, Screen.height);
        Rect safe = Screen.safeArea;
        Vector2 parentSize = parentRect.rect.size;
        Vector2 referenceSize = scaler.referenceResolution;
        if (screenSize == lastScreenSize && safe == lastSafeArea &&
            parentSize == lastParentSize && referenceSize == lastReferenceSize)
            return;

        if (screenSize.x <= 0 || screenSize.y <= 0 || safe.width <= 0 || safe.height <= 0 ||
            parentSize.x <= 0 || parentSize.y <= 0 || referenceSize.x <= 0 || referenceSize.y <= 0)
            return;

        lastScreenSize = screenSize;
        lastSafeArea = safe;
        lastParentSize = parentSize;
        lastReferenceSize = referenceSize;
        Apply(safe, screenSize, parentSize, referenceSize);
    }

    private void Apply(Rect safe, Vector2 screenSize, Vector2 parentSize, Vector2 referenceSize)
    {
        // Nested canvases inherit the root scale. Fit this view inside the usable rectangle.
        Vector2 available = parentSize * (safe.size / screenSize);
        float scale = Mathf.Min(available.x / referenceSize.x, available.y / referenceSize.y);

        panel.anchorMin = panel.anchorMax = safe.center / screenSize;
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = available / scale;
        panel.localScale = new Vector3(scale, scale, 1f);
    }
}
