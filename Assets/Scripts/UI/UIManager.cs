using UnityEngine;
using UnityEngine.UI;
using Core.EventBus;
using WatermelonGame.Game.Events;

namespace WatermelonGame.UI
{
    /// <summary>
    /// Manages the game UI, including score display and game state notifications.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Text _scoreText;
        [SerializeField] private Text _highScoreText;
        [SerializeField] private GameObject _gameOverScreen;
        [SerializeField] private GameObject _pauseScreen;
        [SerializeField] private GameObject _startScreen;

        private int _currentScore = 0;
        private int _highScore = 0;

        private void OnEnable()
        {
            EventBus<ScoreChangedEvent>.Subscribe(OnScoreChanged);
            EventBus<GameStateChangedEvent>.Subscribe(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus<ScoreChangedEvent>.Unsubscribe(OnScoreChanged);
            EventBus<GameStateChangedEvent>.Unsubscribe(OnGameStateChanged);
        }

        private void Start()
        {
            // Initialize UI
            UpdateScoreDisplay(0);
            LoadHighScore();
            ShowScreen(ScreenType.Start);
        }

        private void OnScoreChanged(ScoreChangedEvent e)
        {
            _currentScore = e.NewScore;
            UpdateScoreDisplay(_currentScore);
            
            // Check if new high score
            if (_currentScore > _highScore)
            {
                _highScore = _currentScore;
                SaveHighScore();
            }
        }

        private void OnGameStateChanged(GameStateChangedEvent e)
        {
            switch (e.NewState)
            {
                case Game.GameManager.GameState.NotStarted:
                    ShowScreen(ScreenType.Start);
                    break;
                case Game.GameManager.GameState.Playing:
                    ShowScreen(ScreenType.None);
                    break;
                case Game.GameManager.GameState.Paused:
                    ShowScreen(ScreenType.Pause);
                    break;
                case Game.GameManager.GameState.GameOver:
                    UpdateHighScoreDisplay();
                    ShowScreen(ScreenType.GameOver);
                    break;
            }
        }

        private void UpdateScoreDisplay(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = "Score: " + score;
            }
        }

        private void UpdateHighScoreDisplay()
        {
            if (_highScoreText != null)
            {
                _highScoreText.text = "High Score: " + _highScore;
            }
        }

        private void ShowScreen(ScreenType screenType)
        {
            // Hide all screens first
            if (_startScreen != null) _startScreen.SetActive(false);
            if (_gameOverScreen != null) _gameOverScreen.SetActive(false);
            if (_pauseScreen != null) _pauseScreen.SetActive(false);

            // Show the requested screen
            switch (screenType)
            {
                case ScreenType.Start:
                    if (_startScreen != null) _startScreen.SetActive(true);
                    break;
                case ScreenType.GameOver:
                    if (_gameOverScreen != null) _gameOverScreen.SetActive(true);
                    break;
                case ScreenType.Pause:
                    if (_pauseScreen != null) _pauseScreen.SetActive(true);
                    break;
            }
        }

        private void LoadHighScore()
        {
            _highScore = PlayerPrefs.GetInt("HighScore", 0);
            UpdateHighScoreDisplay();
        }

        private void SaveHighScore()
        {
            PlayerPrefs.SetInt("HighScore", _highScore);
            PlayerPrefs.Save();
        }

        public void OnStartButtonPressed()
        {
            // Notify the game manager to start the game
            // In a more complete implementation, we would have a reference to the GameManager
            // or use another event to communicate with it
            Debug.Log("Start button pressed");
        }

        public void OnRestartButtonPressed()
        {
            // Notify the game manager to restart the game
            Debug.Log("Restart button pressed");
        }

        public void OnPauseButtonPressed()
        {
            // Notify the game manager to pause the game
            Debug.Log("Pause button pressed");
        }

        public void OnResumeButtonPressed()
        {
            // Notify the game manager to resume the game
            Debug.Log("Resume button pressed");
        }

        private enum ScreenType
        {
            None,
            Start,
            GameOver,
            Pause
        }
    }
}