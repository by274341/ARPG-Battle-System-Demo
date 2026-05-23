using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> events = new Dictionary<Type, Delegate>();

    public static void Subscribe<T>(Action<T> handler) where T : EventArgs
    {
        var type = typeof(T);
        if(!events.TryGetValue(type,out var d))
        {
            events[type] = handler;
        }
        else
        {
            events[type] = Delegate.Combine(d, handler);
        }
    }

    public static void Unsubscribe<T>(Action<T> handler) where T : EventArgs
    {
        var type = typeof(T);
        if(events.TryGetValue(type,out var d))
        {
            var removed = Delegate.Remove(d, handler);
            if(removed == null)
            {
                events.Remove(type);
            }
            else
            {
                events[type] = removed;
            }
        }
    }

    public static void Publish<T>(T args)where T: EventArgs
    {
        var type = typeof(T);
        if(events.TryGetValue(type,out var d))
        {
            (d as Action<T>)?.Invoke(args);
        }
    }
}

public class GainEventArgs : EventArgs
{
    public string Uid { get; set; }
    public float Gain { get; set; }
}
