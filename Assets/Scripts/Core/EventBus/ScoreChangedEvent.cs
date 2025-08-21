using Core.EventBus;

namespace WatermelonGame.Game.Events
{
    /// <summary>
    /// Event fired when the player's score changes.
    /// </summary>
    public class ScoreChangedEvent : EventBase
    {
        public int NewScore { get; }
        public int PointsAdded { get; }

        public ScoreChangedEvent(int newScore, int pointsAdded)
        {
            NewScore = newScore;
            PointsAdded = pointsAdded;
        }
    }
}