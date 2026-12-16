using System;
using UnityEngine;

public static class GameFlowEvents
{
    public static event Action OnPlayRequested;
    public static event Action OnPauseRequested;
    public static event Action OnCompleteRequested;
    public static event Action OnMenuRequested;
    public static event Action<GameFlowState> OnStateChanged;

    public static void RequestPlay()
    {
        EventDispatcher.Publish(OnPlayRequested);
    }

    public static void RequestPause()
    {
        EventDispatcher.Publish(OnPauseRequested);
    }

    public static void RequestComplete()
    {
        EventDispatcher.Publish(OnCompleteRequested);
    }

    public static void RequestMenu()
    {
        EventDispatcher.Publish(OnMenuRequested);
    }

    internal static void PublishStateChanged(GameFlowState state)
    {
        EventDispatcher.Publish(OnStateChanged, state);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetListeners()
    {
        OnPlayRequested = null;
        OnPauseRequested = null;
        OnCompleteRequested = null;
        OnMenuRequested = null;
        OnStateChanged = null;
    }
}
