using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

public sealed class CanvasFadeTransition : UIViewTransition
{
    [SerializeField, BoxGroup("Fade Settings"), MinValue(0), SuffixLabel("s", true)]
    private float duration = 0.15f;

    public override async UniTask PlayAsync(CanvasGroup target, float targetAlpha, CancellationToken cancellation)
    {
        float startAlpha = target.alpha;
        float elapsed = 0;
        while (elapsed < duration)
        {
            cancellation.ThrowIfCancellationRequested();
            elapsed += Time.unscaledDeltaTime;
            target.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / duration));
            await UniTask.Yield(PlayerLoopTiming.Update, cancellation);
        }
        cancellation.ThrowIfCancellationRequested();
        ApplyImmediate(target, targetAlpha);
    }
}
