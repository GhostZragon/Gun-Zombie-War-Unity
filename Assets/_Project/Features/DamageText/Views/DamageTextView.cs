using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class DamageTextView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private RectTransform rectTransform;

    [Header("Animation Settings")]
    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float moveDistance = 80f;

    private Sequence sequence;
    private TMP_FontAsset defaultFont;
    private Material defaultMaterial;
    private Color defaultColor;

    public string Text => text.text;

    public event Action<DamageTextView> Completed;

    private void Awake()
    {
        defaultFont = text.font;
        defaultMaterial = text.fontSharedMaterial;
        defaultColor = text.color;
    }

    public void Init(Vector3 spawnPosition, string value, DamageTextStyle? style = null)
    {
        sequence?.Kill();

        var customFont = style?.CustomFont;
        var font = customFont != null ? customFont : defaultFont;
        if (text.font != font)
        {
            text.font = font;
            if (font == defaultFont)
            {
                text.fontSharedMaterial = defaultMaterial;
            }
        }

        text.SetText(value);
        text.color = style?.Color ?? defaultColor;

        rectTransform.anchoredPosition = spawnPosition;
        rectTransform.localScale = Vector3.one;

        PlayAnimation();
    }

    private void PlayAnimation()
    {
        var targetY =
            rectTransform.anchoredPosition.y + moveDistance;

        sequence = DOTween.Sequence();

        sequence.Join(
            rectTransform
                .DOAnchorPosY(targetY, duration)
                .SetEase(Ease.OutQuad)
        );

        sequence.Join(
            text.DOFade(0f, duration)
                .SetEase(Ease.InQuad)
        );

        sequence.OnComplete(() =>
        {
            sequence = null;
            Completed?.Invoke(this);
        });
    }

    private void OnDisable()
    {
        sequence?.Kill();
        sequence = null;
    }
}
