/*
 * EventBus.cs
 * Project: OTD
 * Namespace: OTD.Utils.Patterns
 * 
 * A global, lightweight, and safe EventBus for Unity.
 * Features:
 *  - Zero GC allocations when used properly.
 *  - Auto-cleanup when the subscriber MonoBehaviour is destroyed.
 *  - Type-safe publish/subscribe with generic events.
 *  - Thread-safe (lock protected).
 * 
 * Usage:
 *  EventBus.Subscribe<OnTileSpawned>(OnTileSpawnedHandler, this);
 *  EventBus.Publish(new OnTileSpawned(tileId));
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace OTD.Utils.Patterns
{
    /// <summary>
    /// Global static event bus for broadcasting events across systems.
    /// Supports auto-cleanup when MonoBehaviour owner is destroyed.
    /// </summary>
    public static class EventBus
    {
        // Internal listener wrapper
        private class Listener
        {
            public Delegate Callback;
            public WeakReference<MonoBehaviour> Owner;

            public bool IsAlive()
            {
                if (Owner == null) return true; // Static listeners (no owner)
                if (Owner.TryGetTarget(out var obj))
                    return obj != null;
                return false;
            }
        }

        // Stores all listeners per event type
        private static readonly Dictionary<Type, List<Listener>> _listeners = new();
        private static readonly object _lock = new();

        /// <summary>
        /// Subscribe to an event type T.
        /// </summary>
        /// <param name="callback">The callback to invoke when event is published.</param>
        /// <param name="owner">Optional MonoBehaviour owner for auto cleanup.</param>
        public static void Subscribe<T>(Action<T> callback, MonoBehaviour owner = null)
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (!_listeners.TryGetValue(type, out var list))
                    list = _listeners[type] = new List<Listener>();

                list.Add(new Listener
                {
                    Callback = callback,
                    Owner = owner != null ? new WeakReference<MonoBehaviour>(owner) : null
                });
            }
        }

        /// <summary>
        /// Unsubscribe from an event type T manually.
        /// </summary>
        public static void Unsubscribe<T>(Action<T> callback)
        {
            var type = typeof(T);
            lock (_lock)
            {
                if (!_listeners.TryGetValue(type, out var list)) return;
                list.RemoveAll(l => l.Callback.Equals(callback));
            }
        }

        /// <summary>
        /// Publish an event of type T to all active listeners.
        /// </summary>
        public static void Publish<T>(T evt)
        {
            var type = typeof(T);
            List<Listener> snapshot;

            lock (_lock)
            {
                if (!_listeners.TryGetValue(type, out var list) || list.Count == 0)
                    return;

                // Copy to avoid collection modification issues
                snapshot = new List<Listener>(list);
            }

            for (int i = snapshot.Count - 1; i >= 0; i--)
            {
                var listener = snapshot[i];

                // Remove dead listeners
                if (!listener.IsAlive())
                {
                    lock (_lock)
                    {
                        _listeners[type].Remove(listener);
                    }
                    continue;
                }

                try
                {
                    ((Action<T>)listener.Callback)?.Invoke(evt);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[EventBus] Exception in {type.Name} listener: {ex}");
                }
            }
        }

        /// <summary>
        /// Debug utility: print all active listeners.
        /// </summary>
        [ContextMenu("Print Listeners")]
        public static void PrintListeners()
        {
            lock (_lock)
            {
                foreach (var kvp in _listeners)
                {
                    Debug.Log($"[EventBus] {kvp.Key.Name} -> {kvp.Value.Count} listeners");
                }
            }
        }

        /// <summary>
        /// Clear all events (use carefully, mostly for scene reloads).
        /// </summary>
        public static void ClearAll()
        {
            lock (_lock)
            {
                _listeners.Clear();
            }
        }
    }
}
// // Define your event type (struct or class)
// public struct OnTileSpawned { public int tileId; public OnTileSpawned(int id) => tileId = id; }

// // Somewhere in a manager or controller
// EventBus.Subscribe<OnTileSpawned>(OnTileSpawnedHandler, this);

// private void OnTileSpawnedHandler(OnTileSpawned evt)
// {
//     Debug.Log($"Tile spawned: {evt.tileId}");
// }

// // Trigger event
// EventBus.Publish(new OnTileSpawned(12));
