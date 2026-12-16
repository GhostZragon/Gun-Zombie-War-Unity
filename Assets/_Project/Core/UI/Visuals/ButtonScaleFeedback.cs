using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

public sealed class ButtonScaleFeedback : UIButtonFeedback
{
    [SerializeField, BoxGroup("Click Feedback"), PropertyRange(0.5f, 1), SuffixLabel("x", true)]
    private float pressedScale = 0.94f;

    [SerializeField, BoxGroup("Click Feedback"), MinValue(0), SuffixLabel("s", true)]
    private float duration = 0.12f;

    private Vector3 originalScale;
    private CancellationTokenSource feedbackCancellation;

    protected override void Awake()
    {
        base.Awake();
        originalScale = transform.localScale;
    }

    protected override void PlayFeedback()
    {
        ResetVisuals();
        var source = new CancellationTokenSource();
        feedbackCancellation = source;
        transform.localScale = originalScale * pressedScale;
        RestoreScaleAsync(source).Forget();
    }

    protected override void ResetVisuals()
    {
        CancellationTokenSource previous = feedbackCancellation;
        feedbackCancellation = null;
        previous?.Cancel();
        transform.localScale = originalScale;
    }

    private async UniTask RestoreScaleAsync(CancellationTokenSource source)
    {
        CancellationToken cancellation = source.Token;
        try
        {
            Vector3 startScale = transform.localScale;
            float elapsed = 0;
            while (elapsed < duration)
            {
                cancellation.ThrowIfCancellationRequested();
                elapsed += Time.unscaledDeltaTime;
                transform.localScale = Vector3.Lerp(startScale, originalScale, Mathf.Clamp01(elapsed / duration));
                await UniTask.Yield(PlayerLoopTiming.Update, cancellation);
            }
            cancellation.ThrowIfCancellationRequested();
            transform.localScale = originalScale;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // ResetVisuals restores the baseline when this feedback is replaced.
        }
        finally
        {
            if (ReferenceEquals(feedbackCancellation, source))
            {
                feedbackCancellation = null;
            }
            source.Dispose();
        }
    }
}
