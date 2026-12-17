using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class DamageTextView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private RectTransform textRect;
    [SerializeField] private RectTransform rootRect;

    [Header("Animation Settings")]
    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float moveDistance = 80f;
    [SerializeField] private Vector2 angleRange = new(30f, 150f);
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [SerializeField] private float startScale = 1.2f;
    [SerializeField] private float endScale = 0.4f;
    private Sequence sequence;
    private TMP_FontAsset defaultFont;
    private Material defaultMaterial;
    private Color defaultColor;
    public DamageTextData Data { get; private set; }

    public string Text => text.text;

    public event Action<DamageTextView> Completed;

    private void Awake()
    {
        defaultFont = text.font;
        defaultMaterial = text.fontSharedMaterial;
        defaultColor = text.color;
    }

    public void Init(Vector2 spawnPosition, DamageTextData data, DamageTextStyle? style = null)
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

        Data = data;
        text.SetText(data.Text);
        text.color = style?.Color ?? defaultColor;

        SetLocalPosition(spawnPosition);
        rootRect.localScale = Vector3.one;
        textRect.anchoredPosition = Vector2.zero;

        PlayAnimation();
    }

    public void SetLocalPosition(Vector2 position)
    {
        rootRect.localPosition = position;
    }

    private void PlayAnimation()
    {
        float angle = UnityEngine.Random.Range(angleRange.x, angleRange.y) * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 targetPosition = direction * moveDistance;

        textRect.localScale = Vector3.one * startScale;

        sequence = DOTween.Sequence();

        sequence.Join(textRect.DOAnchorPos(targetPosition, duration).SetEase(moveEase));
        sequence.Join(textRect.DOScale(endScale, duration).SetEase(Ease.InQuad));
        sequence.Join(text.DOFade(0f, duration).SetEase(Ease.InQuad));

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
