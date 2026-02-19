using System;
using System.Collections.Generic;

/// <summary>
/// Lightweight, type-safe publish/subscribe event bus.
/// Subscribers and publishers are fully decoupled — no direct references required.
/// </summary>
/// <remarks>
/// Thread safety: this class is NOT thread-safe. All calls must be made from the main
/// Unity thread. If cross-thread events are needed, marshal through
/// <c>UnityMainThreadDispatcher</c> or a similar utility.
/// </remarks>
public static class GameEventBus
{
    private static readonly Dictionary<Type, Delegate> _handlers = new();

    /// <summary>Registers <paramref name="handler"/> to receive events of type <typeparamref name="T"/>.</summary>
    public static void Subscribe<T>(Action<T> handler)
    {
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        var key = typeof(T);
        _handlers[key] = _handlers.TryGetValue(key, out var existing)
            ? Delegate.Combine(existing, handler)
            : handler;
    }

    /// <summary>Removes a previously registered <paramref name="handler"/>.</summary>
    public static void Unsubscribe<T>(Action<T> handler)
    {
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        var key = typeof(T);
        if (!_handlers.TryGetValue(key, out var existing)) return;

        var updated = Delegate.Remove(existing, handler);
        if (updated == null)
            _handlers.Remove(key);
        else
            _handlers[key] = updated;
    }

    /// <summary>
    /// Dispatches <paramref name="eventData"/> to every subscriber registered for
    /// <typeparamref name="T"/>. If there are no subscribers the call is a no-op.
    /// </summary>
    public static void Publish<T>(T eventData)
    {
        if (_handlers.TryGetValue(typeof(T), out var handler))
            ((Action<T>)handler).Invoke(eventData);
    }

    /// <summary>
    /// Removes ALL subscriptions. Intended for use in test tear-downs or full scene
    /// reloads where stale delegates must be cleared.
    /// </summary>
    public static void Clear() => _handlers.Clear();
}