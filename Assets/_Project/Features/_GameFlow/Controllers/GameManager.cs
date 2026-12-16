using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class GameManager
{
    private readonly GameFlowModel model;
    private readonly UserController user;
    private int sessionVersion;

    public bool IsReady => user.IsInitialized;
    public GameFlowState State => model.State;
    public bool IsCompleted => model.State == GameFlowState.Completed;
    public event Action<Exception> OnSaveFailed;

    public GameManager(GameFlowModel model, UserController user)
    {
        this.model = model ?? throw new ArgumentNullException(nameof(model));
        this.user = user ?? throw new ArgumentNullException(nameof(user));
    }

    public void BeginSession()
    {
        if (!IsReady)
        {
            throw new InvalidOperationException("User must be loaded before starting gameplay.");
        }

        sessionVersion++;
        model.SetState(GameFlowState.Playing);
    }

    public void TogglePause()
    {
        if (model.State == GameFlowState.Playing)
        {
            model.SetState(GameFlowState.Paused);
        }
        else if (model.State == GameFlowState.Paused)
        {
            model.SetState(GameFlowState.Playing);
        }
    }

    public async UniTask CompleteSessionAsync(CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (model.State != GameFlowState.Playing)
        {
            return;
        }

        int completingSession = sessionVersion;
        model.SetState(GameFlowState.Saving);
        try
        {
            await user.RecordCompletedGameAsync(cancellation);
            if (completingSession == sessionVersion)
            {
                model.SetState(GameFlowState.Completed);
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            if (completingSession == sessionVersion)
            {
                model.SetState(GameFlowState.Failed);
            }
        }
        catch (Exception exception)
        {
            if (completingSession == sessionVersion)
            {
                model.SetState(GameFlowState.Failed);
            }
            OnSaveFailed?.Invoke(exception);
        }
    }

    public void EndSession()
    {
        sessionVersion++;
        model.SetState(GameFlowState.Menu);
    }
}
