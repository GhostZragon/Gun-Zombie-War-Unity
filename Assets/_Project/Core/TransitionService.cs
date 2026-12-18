using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class TransitionService : MonoSingleton<TransitionService>
{
    [SerializeField] private CanvasGroup canvasGroup;

    protected override void OnSingletonAwake()
    {
        base.OnSingletonAwake();
        canvasGroup.alpha = 0;
        canvasGroup.gameObject.SetActive(false);
    }

    public async UniTask FadeIn(float duration)
    {
        canvasGroup.gameObject.SetActive(true);
        await canvasGroup.DOFade(1f, duration).SetEase(Ease.InOutSine).AsyncWaitForCompletion();
    }

    public async UniTask FadeOut(float duration)
    {
        await canvasGroup.DOFade(0f, duration).SetEase(Ease.InOutSine).AsyncWaitForCompletion();
        canvasGroup.gameObject.SetActive(false);
    }

    public async UniTask FadeWithCallback(Action callback, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            await FadeIn(0.25f);
            token.ThrowIfCancellationRequested();
            callback?.Invoke();
            await UniTask.WaitForSeconds(0.2f, false, PlayerLoopTiming.Update, token);
        }
        finally
        {
            if (this != null && canvasGroup != null)
                await FadeOut(0.25f);
        }
    }
}