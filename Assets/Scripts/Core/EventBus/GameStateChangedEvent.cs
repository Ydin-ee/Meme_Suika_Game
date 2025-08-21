using Core.EventBus;

namespace WatermelonGame.Game.Events
{
    /// <summary>
    /// Event fired when the game state changes.
    /// </summary>
    public class GameStateChangedEvent : EventBase
    {
        public GameManager.GameState NewState { get; }
        public GameManager.GameState PreviousState { get; }

        public GameStateChangedEvent(GameManager.GameState newState, GameManager.GameState previousState)
        {
            NewState = newState;
            PreviousState = previousState;
        }
    }
}