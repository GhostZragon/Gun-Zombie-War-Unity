using System;
using Cysharp.Threading.Tasks;
using System.Threading;

public sealed class GameFlowController : IDisposable
{
    private readonly GameFlowModel model;
    private readonly Action<string> loadScene;
    private readonly GameManager gameManager;
    private readonly CancellationToken cancellation;
    private GameFlowView view;
    private bool isDisposed;

    private bool CanHandleRequests => !isDisposed && !cancellation.IsCancellationRequested && gameManager.IsReady;

    public GameFlowController(GameFlowModel model, Action<string> loadScene, GameManager gameManager, CancellationToken cancellation)
    {
        this.model = model ?? throw new ArgumentNullException(nameof(model));
        this.loadScene = loadScene ?? throw new ArgumentNullException(nameof(loadScene));
        this.gameManager = gameManager ?? throw new ArgumentNullException(nameof(gameManager));
        this.cancellation = cancellation;
        model.OnStateChanged += StateChangedHandler;
        GameFlowEvents.OnPlayRequested += PlayRequestedHandler;
        GameFlowEvents.OnPauseRequested += PauseRequestedHandler;
        GameFlowEvents.OnCompleteRequested += CompleteRequestedHandler;
        GameFlowEvents.OnMenuRequested += MenuRequestedHandler;
    }

    public void Bind(GameFlowView sceneView)
    {
        if (isDisposed)
        {
            throw new ObjectDisposedException(nameof(GameFlowController));
        }

        if (sceneView == null)
        {
            throw new ArgumentNullException(nameof(sceneView));
        }

        if (view != null)
        {
            Unbind(view);
        }

        view = sceneView;
        view.OnReleased += ViewReleasedHandler;
        view.Render(model.State);
    }

    public void Unbind(GameFlowView sceneView)
    {
        if (!ReferenceEquals(view, sceneView) || ReferenceEquals(sceneView, null))
        {
            return;
        }

        sceneView.OnReleased -= ViewReleasedHandler;
        view = null;
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        GameFlowEvents.OnPlayRequested -= PlayRequestedHandler;
        GameFlowEvents.OnPauseRequested -= PauseRequestedHandler;
        GameFlowEvents.OnCompleteRequested -= CompleteRequestedHandler;
        GameFlowEvents.OnMenuRequested -= MenuRequestedHandler;
        Unbind(view);
        model.OnStateChanged -= StateChangedHandler;
    }

    private void PlayRequestedHandler()
    {
        if (CanHandleRequests && model.State == GameFlowState.Menu)
        {
            loadScene(SceneNames.GAMEPLAY);
        }
    }

    private void MenuRequestedHandler()
    {
        bool canReturnToMenu = model.State is GameFlowState.Playing or GameFlowState.Paused or GameFlowState.Completed or GameFlowState.Failed;
        if (CanHandleRequests && canReturnToMenu)
        {
            loadScene(SceneNames.MAIN_MENU);
        }
    }

    private void PauseRequestedHandler()
    {
        if (CanHandleRequests)
        {
            gameManager.TogglePause();
        }
    }

    private void CompleteRequestedHandler()
    {
        if (CanHandleRequests)
        {
            gameManager.CompleteSessionAsync(cancellation).Forget();
        }
    }

    private void ViewReleasedHandler()
    {
        Unbind(view);
    }

    private void StateChangedHandler(GameFlowState state)
    {
        if (view != null)
        {
            view.Render(state);
        }

        GameFlowEvents.PublishStateChanged(state);
    }
}
