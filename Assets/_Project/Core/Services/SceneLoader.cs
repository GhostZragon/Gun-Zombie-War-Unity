using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneLoader : MonoBehaviour
{
    private const float SCENE_ACTIVATION_PROGRESS = 0.9f;

    private CancellationTokenSource lifetime;
    private AsyncOperation activeOperation;

    public bool IsLoading { get; private set; }

    public event Action OnLoadStarted;
    public event Action<float> OnProgressChanged;
    public event Action<string> OnLoadCompleted;
    public event Action OnLoadFailed;

    private void OnEnable()
    {
        lifetime = new CancellationTokenSource();
    }

    public void LoadScene(string sceneName)
    {
        if (IsLoading || !isActiveAndEnabled || (activeOperation != null && !activeOperation.isDone))
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene is missing from Build Settings: " + sceneName);
            OnLoadFailed?.Invoke();
            return;
        }

        IsLoading = true;
        LoadSceneAsync(sceneName, lifetime.Token).Forget();
    }

    private async UniTask LoadSceneAsync(string sceneName, CancellationToken cancellation)
    {
        bool hasCompleted = false;
        try
        {
            OnLoadStarted?.Invoke();
            OnProgressChanged?.Invoke(0);
            await UniTask.NextFrame(cancellationToken: cancellation);
            activeOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (activeOperation == null)
            {
                throw new InvalidOperationException("Scene loading did not create an operation.");
            }

            while (!activeOperation.isDone)
            {
                OnProgressChanged?.Invoke(Mathf.Clamp01(activeOperation.progress / SCENE_ACTIVATION_PROGRESS));
                await UniTask.Yield(PlayerLoopTiming.Update, cancellation);
            }

            // Allow scene-local Start methods to finish before announcing readiness.
            await UniTask.NextFrame(cancellationToken: cancellation);
            OnProgressChanged?.Invoke(1);
            hasCompleted = true;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // A native scene operation can finish after its owner stops observing it.
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            IsLoading = false;
            if (activeOperation != null && activeOperation.isDone)
            {
                activeOperation = null;
            }
        }

        if (hasCompleted)
        {
            OnLoadCompleted?.Invoke(sceneName);
        }
        else
        {
            OnLoadFailed?.Invoke();
        }
    }

    private void OnDisable()
    {
        lifetime?.Cancel();
        lifetime?.Dispose();
        lifetime = null;
    }
}
