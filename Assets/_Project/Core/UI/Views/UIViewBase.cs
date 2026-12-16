using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(CanvasGroup))]
public class UIViewBase : MonoBehaviour, IUIView
{
    [FormerlySerializedAs("CanvasLoading")]
    [FormerlySerializedAs("canvasGroup")]
    [FormerlySerializedAs("CanvasRoot")]
    [SerializeField, BoxGroup("View References", Order = -30), Required]
    private CanvasGroup canvasRoot;

    [SerializeField, BoxGroup("View References")]
    [Tooltip("Optional visual strategy. A view without a transition applies visibility immediately.")]
    private UIViewTransition transition;

    [SerializeField, BoxGroup("Visibility", Order = -20), LabelText("Visible On Awake")]
    private bool isVisibleOnAwake = true;

    private CancellationTokenSource transitionCancellation;
    private bool isInitialized;

    [ShowInInspector, ReadOnly, FoldoutGroup("View Runtime", false, Order = 10)]
    public bool IsVisible { get; private set; }

    [ShowInInspector, ReadOnly, FoldoutGroup("View Runtime")]
    public bool IsTransitioning { get; private set; }

    public event Action OnShown;
    public event Action OnHidden;
    public event Action OnReleased;

    protected virtual void Awake()
    {
        InitializeView();
    }

    [Button("Show View"), BoxGroup("View Actions", Order = 20)]
    [EnableIf("@UnityEngine.Application.isPlaying && isActiveAndEnabled")]
    public void Show(bool immediate = false)
    {
        SetVisible(true, immediate);
    }

    [Button("Hide View"), BoxGroup("View Actions")]
    [EnableIf("@UnityEngine.Application.isPlaying && isActiveAndEnabled")]
    public void Hide(bool immediate = false)
    {
        SetVisible(false, immediate);
    }

    public void SetVisible(bool shouldShow, bool immediate = false)
    {
        InitializeView();
        if (IsVisible == shouldShow && !immediate)
        {
            return;
        }

        bool hasChanged = IsVisible != shouldShow || IsTransitioning;
        CancelTransition();
        IsVisible = shouldShow;
        canvasRoot.interactable = false;
        canvasRoot.blocksRaycasts = shouldShow;
        if (immediate || transition == null || !isActiveAndEnabled)
        {
            ApplyVisibility();
            if (hasChanged)
            {
                PublishVisibility();
            }
            return;
        }

        IsTransitioning = true;
        var source = new CancellationTokenSource();
        transitionCancellation = source;
        TransitionAsync(source).Forget();
    }

    private void InitializeView()
    {
        if (isInitialized)
        {
            return;
        }

        ResolveReferences();
        if (canvasRoot == null)
        {
            canvasRoot = gameObject.AddComponent<CanvasGroup>();
        }

        IsVisible = isVisibleOnAwake;
        isInitialized = true;
        ApplyVisibility();
    }

    protected virtual void Reset()
    {
        ResolveReferences();
    }

    private void ResolveReferences()
    {
        if (canvasRoot == null)
        {
            canvasRoot = GetComponent<CanvasGroup>();
        }
        if (transition == null)
        {
            transition = GetComponent<UIViewTransition>();
        }
    }

    private async UniTask TransitionAsync(CancellationTokenSource source)
    {
        CancellationToken cancellation = source.Token;
        try
        {
            await transition.PlayAsync(canvasRoot, IsVisible ? 1 : 0, cancellation);
            cancellation.ThrowIfCancellationRequested();
            if (ReferenceEquals(transitionCancellation, source))
            {
                transitionCancellation = null;
                IsTransitioning = false;
                ApplyVisibility();
                PublishVisibility();
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // A newer visibility request owns the final visual state.
        }
        catch (Exception exception)
        {
            if (ReferenceEquals(transitionCancellation, source))
            {
                transitionCancellation = null;
                IsTransitioning = false;
                ApplyVisibility();
            }
            Debug.LogException(exception);
        }
        finally
        {
            source.Dispose();
        }
    }

    private void ApplyVisibility()
    {
        float alpha = IsVisible ? 1 : 0;
        if (transition != null)
        {
            transition.ApplyImmediate(canvasRoot, alpha);
        }
        canvasRoot.alpha = alpha;
        canvasRoot.interactable = IsVisible;
        canvasRoot.blocksRaycasts = IsVisible;
    }

    private void PublishVisibility()
    {
        if (IsVisible)
        {
            EventDispatcher.Publish(OnShown);
        }
        else
        {
            EventDispatcher.Publish(OnHidden);
        }
    }

    private void CancelTransition()
    {
        CancellationTokenSource previous = transitionCancellation;
        transitionCancellation = null;
        IsTransitioning = false;
        previous?.Cancel();
    }

    protected virtual void OnDisable()
    {
        CancelTransition();
        if (isInitialized)
        {
            ApplyVisibility();
        }
    }

    protected virtual void OnDestroy()
    {
        CancelTransition();
        EventDispatcher.Publish(OnReleased);
    }
}
