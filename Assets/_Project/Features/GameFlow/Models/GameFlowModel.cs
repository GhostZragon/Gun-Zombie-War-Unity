using System;

public enum GameFlowState
{
    Preloading,
    Menu,
    Loading,
    Playing,
    Paused,
    Completed,
    Failed,
    Saving
}

public sealed class GameFlowModel
{
    public GameFlowState State { get; private set; } = GameFlowState.Preloading;
    public event Action<GameFlowState> OnStateChanged;

    public void SetState(GameFlowState nextState)
    {
        if (State == nextState)
        {
            return;
        }
        State = nextState;
        OnStateChanged?.Invoke(nextState);
    }
}
