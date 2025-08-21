# EventBus System

This directory contains a simple, generic, global event bus implementation for the Watermelon Game project. It adheres to the design principle of **Loose Coupling** by enabling event-driven communication between components without direct references.

## Files

- `EventBase.cs`: The abstract base class for all events. Ensures a common structure.
- `EventBus.cs`: The core static class that manages subscriptions and publishing for generic event types.
- `Example/EventBusExample.cs`: An example demonstrating how to define an event, publish it from a `ScoreManager`, and subscribe to it in a `ScoreDisplay`.

## Usage

1.  **Define an Event**: Create a class that inherits from `EventBase` to represent a specific event and its data.
    ```csharp
    public class GameStartedEvent : EventBase { }
    ```
2.  **Publish an Event**: Call `EventBus<YourEventType>.Publish(eventInstance)` from the component that triggers the event.
    ```csharp
    EventBus<GameStartedEvent>.Publish(new GameStartedEvent());
    ```
3.  **Subscribe to an Event**: In the component that needs to react, subscribe to the event in `OnEnable` or `Start`.
    ```csharp
    private void OnEnable()
    {
        EventBus<GameStartedEvent>.Subscribe(OnGameStarted);
    }
    private void OnGameStarted(GameStartedEvent e)
    {
        // React to the event
    }
    ```
4.  **Unsubscribe**: Always unsubscribe in `OnDisable` to prevent memory leaks.
    ```csharp
    private void OnDisable()
    {
        EventBus<GameStartedEvent>.Unsubscribe(OnGameStarted);
    }
    ```

This system provides a clean and decoupled way to manage interactions between different parts of the game.