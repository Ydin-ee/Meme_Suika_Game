using UnityEngine;

namespace Core.EventBus.Example
{
    // Example event data class
    public class ScoreChangedEvent : EventBase
    {
        public int NewScore { get; }

        public ScoreChangedEvent(int newScore)
        {
            NewScore = newScore;
        }
    }

    // Example publisher
    public class ScoreManager : MonoBehaviour
    {
        private int _currentScore = 0;

        public void AddScore(int points)
        {
            _currentScore += points;
            // Publish the event
            EventBus<ScoreChangedEvent>.Publish(new ScoreChangedEvent(_currentScore));
        }
    }

    // Example subscriber
    public class ScoreDisplay : MonoBehaviour
    {
        private void OnEnable()
        {
            // Subscribe to the event
            EventBus<ScoreChangedEvent>.Subscribe(OnScoreChanged);
        }

        private void OnDisable()
        {
            // Unsubscribe to prevent memory leaks
            EventBus<ScoreChangedEvent>.Unsubscribe(OnScoreChanged);
        }

        private void OnScoreChanged(ScoreChangedEvent e)
        {
            Debug.Log($"Score updated to: {e.NewScore}");
            // Update UI here
        }
    }
}