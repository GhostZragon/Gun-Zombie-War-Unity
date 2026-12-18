using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Synchronous event bus for the Unity main thread. Pair subscriptions with unsubscriptions.</summary>
public static class GlobalEvent
{
    private static readonly Dictionary<Type, Delegate> Handlers = new Dictionary<Type, Delegate>();

    public static void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        Handlers.TryGetValue(typeof(T), out var current);
        Handlers[typeof(T)] = Delegate.Combine(current, handler);
    }

    public static void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
    {
        if (!Handlers.TryGetValue(typeof(T), out var current))
            return;

        var remaining = Delegate.Remove(current, handler);
        if (remaining == null)
            Handlers.Remove(typeof(T));
        else
            Handlers[typeof(T)] = remaining;
    }

    public static void Publish<T>(T message) where T : struct, IGameEvent
    {
        if (Handlers.TryGetValue(typeof(T), out var current))
            EventDispatcher.Publish((Action<T>)current, message);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetListeners()
    {
        Handlers.Clear();
    }
}
