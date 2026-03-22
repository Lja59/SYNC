using System;
using System.Collections.Generic;
public static class GameEventBus
{
    private static readonly Dictionary<Type, Delegate> _handlers = new();
    public static void Subscribe<T>(Action<T> handler)
    {
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        var key = typeof(T);
        _handlers[key] = _handlers.TryGetValue(key, out var existing) ? Delegate.Combine(existing, handler) : handler;
    }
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
    public static void Publish<T>(T eventData)
    {
        if (_handlers.TryGetValue(typeof(T), out var handler))
            ((Action<T>)handler).Invoke(eventData);
    }
    public static void Clear() => _handlers.Clear();
}