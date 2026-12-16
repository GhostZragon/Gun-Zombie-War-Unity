using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class UIViewTransition : MonoBehaviour
{
    public abstract UniTask PlayAsync(CanvasGroup target, float targetAlpha, CancellationToken cancellation);

    public virtual void ApplyImmediate(CanvasGroup target, float targetAlpha)
    {
        target.alpha = targetAlpha;
    }
}
