using System;
using System.Collections.Generic;
using UnityEngine;

namespace Peacock.Core
{
    // ═══════════════════════════════════════════════════════════════
    //  EVENT DATA STRUCTS
    //  Plain data — no MonoBehaviour dependency.
    //  Add new events here as the project grows.
    // ═══════════════════════════════════════════════════════════════

    public struct PlayerDiedEvent
    {
        public Vector2 DeathPosition;
        public int CoinsLost;
    }

    public struct PlayerRespawnedEvent
    {
        public Vector2 SpawnPosition;
    }

    public struct PlayerDamagedEvent
    {
        public int DamageTaken;
        public int CurrentHealth;
    }

    public struct CheckpointActivatedEvent
    {
        public string CheckpointGUID;
        public Vector2 Position;
    }

    public struct EnemyDiedEvent
    {
        public int EnemyInstanceID;
        public Vector2 Position;
        public int CoinsDropped;
    }

    public struct CoinShadeCollectedEvent
    {
        public int CoinsRecovered;
    }

    public struct TimeRewindStartedEvent { }
    public struct TimeRewindEndedEvent { }

    public struct TimeFreezeStartedEvent
    {
        public float Duration;
    }

    public struct TimeFreezeEndedEvent { }

    public struct GameStateChangedEvent
    {
        public GameState NewState;
    }

    // ═══════════════════════════════════════════════════════════════
    //  EVENT BUS
    //  Lightweight static pub/sub system. No Unity dependencies.
    //  Usage:
    //    EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);   // in OnEnable
    //    EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied); // in OnDisable
    //    EventBus.Publish(new PlayerDiedEvent { ... });        // anywhere
    // ═══════════════════════════════════════════════════════════════

    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();

        /// <summary>Subscribe to an event type. Call in OnEnable.</summary>
        public static void Subscribe<T>(Action<T> listener)
        {
            var key = typeof(T);
            if (_events.TryGetValue(key, out Delegate existing))
                _events[key] = Delegate.Combine(existing, listener);
            else
                _events[key] = listener;
        }

        /// <summary>Unsubscribe from an event type. Call in OnDisable.</summary>
        public static void Unsubscribe<T>(Action<T> listener)
        {
            var key = typeof(T);
            if (_events.TryGetValue(key, out Delegate existing))
            {
                var result = Delegate.Remove(existing, listener);
                if (result == null)
                    _events.Remove(key);
                else
                    _events[key] = result;
            }
        }

        /// <summary>Fire an event. All subscribers receive it immediately (synchronous).</summary>
        public static void Publish<T>(T eventData)
        {
            if (_events.TryGetValue(typeof(T), out Delegate existing))
                (existing as Action<T>)?.Invoke(eventData);
        }

        /// <summary>Remove all listeners. Call on scene unload to prevent stale references.</summary>
        public static void Clear() => _events.Clear();
    }
}
