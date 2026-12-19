using DG.Tweening;
using UnityEngine;

public class EnemyShaderController : MonoBehaviour
{
    [Header("Renderers")]
    [SerializeField] private Renderer[] targets;

    [Header("Flash")]
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField, ColorUsage(true, true)] private Color flashColor = Color.white;

    [Header("Dissolve")]
    [SerializeField] private float dissolveDelay => Random.Range(minDissolveDelay, maxDissolveDelay);
    [SerializeField,Min(0.1f)] private float minDissolveDelay = 0.5f;
    [SerializeField, Min(0.1f)] private float maxDissolveDelay = 0.5f;
    [SerializeField] private float dissolveDuration = 1.5f;

    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");
    private static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");
    private static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");
    private static readonly int DissolveSeedID = Shader.PropertyToID("_DissolveSeed");

    private MaterialPropertyBlock block;
    private Tween flashTween;
    private Tween dissolveTween;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        ResetEffects();
    }

    public void PlayFlash()
    {
        flashTween?.Kill();
        SetFlash(1f);

        flashTween = DOVirtual.Float(1f, 0f, flashDuration, SetFlash).SetEase(Ease.OutQuad).OnKill(() => flashTween = null);
    }

    private void SetFlash(float value)
    {
        SetFloat(FlashAmountID, value);
    }

    public void PlayDissolve(TweenCallback onComplete = null)
    {
        dissolveTween?.Kill();
        SetFloat(DissolveSeedID, Random.Range(0, 4096));
        SetDissolve(0f);

        dissolveTween = DOVirtual.Float(0f, 1f, dissolveDuration, SetDissolve).SetDelay(dissolveDelay).SetEase(Ease.Linear).OnComplete(onComplete).OnKill(() => dissolveTween = null);
    }

    private void SetDissolve(float value)
    {
        SetFloat(DissolveAmountID, value);
    }

    private void SetFloat(int propertyID, float value)
    {
        foreach (var target in targets)
        {
            if (!target) continue;

            target.GetPropertyBlock(block);
            block.SetFloat(propertyID, value);
            target.SetPropertyBlock(block);
        }
    }

    private void ResetEffects()
    {
        foreach (var target in targets)
        {
            if (!target) continue;

            target.GetPropertyBlock(block);
            block.SetColor(FlashColorID, flashColor);
            block.SetFloat(FlashAmountID, 0f);
            block.SetFloat(DissolveAmountID, 0f);
            block.SetFloat(DissolveSeedID, 0f);
            target.SetPropertyBlock(block);
        }
    }

    private void OnDisable()
    {
        flashTween?.Kill();
        dissolveTween?.Kill();
        ResetEffects();
    }
}