using System;
using System.Collections.Generic;

namespace Core.EventBus
{
    /// <summary>
    /// A simple global event bus implementation for decoupled communication.
    /// Allows objects to subscribe to and publish events without direct references.
    /// </summary>
    public static class EventBus<T> where T : EventBase
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

        /// <summary>
        /// Subscribe an action to an event type.
        /// </summary>
        /// <param name="action">The action to invoke when the event is published.</param>
        public static void Subscribe(Action<T> action)
        {
            var eventType = typeof(T);
            if (!_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType] = new List<Delegate>();
            }
            _subscribers[eventType].Add(action);
        }

        /// <summary>
        /// Unsubscribe an action from an event type.
        /// </summary>
        /// <param name="action">The action to remove.</param>
        public static void Unsubscribe(Action<T> action)
        {
            var eventType = typeof(T);
            if (_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType].Remove(action);
                // Optional: Clean up the list if it's empty
                if (_subscribers[eventType].Count == 0)
                {
                    _subscribers.Remove(eventType);
                }
            }
        }

        /// <summary>
        /// Publish an event to all subscribers.
        /// </summary>
        /// <param name="event">The event instance to publish.</param>
        public static void Publish(T @event)
        {
            var eventType = typeof(T);
            if (_subscribers.ContainsKey(eventType))
            {
                // Iterate over a copy to avoid issues if subscribers are removed during invocation
                var subscribersCopy = new List<Delegate>(_subscribers[eventType]);
                foreach (var subscriber in subscribersCopy)
                {
                    if (subscriber is Action<T> action)
                    {
                        action(@event);
                    }
                }
            }
        }
    }
}