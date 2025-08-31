using UnityEngine;
using Core.EventBus;
using WatermelonGame.Game.Events;
using WatermelonGame.Fruit;
using WatermelonGame.Audio;

namespace WatermelonGame.Game
{
    /// <summary>
    /// Main game manager that controls the overall game flow and state.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum GameState
        {
            NotStarted,
            Playing,
            Paused,
            GameOver
        }

        [Header("Game Dependencies")]
        [SerializeField] private Fruit.FruitSpawner _fruitSpawner;
        [SerializeField] private GameOverLine _gameOverLine; // Visual representation of game over line
        [SerializeField] private Transform _gameField; // Reference to the game field transform
        [SerializeField] private float _fieldWidth = 10f; // Width of the game field
        [SerializeField] private float _fieldHeight = 15f; // Height of the game field

        [Header("Gameplay Settings")]
        [SerializeField] private int _maxFruitTypeIndex = 3; // Maximum fruit type index for spawning (e.g., 3 = Lemon)

        [Header("Data")]
        [SerializeField] private Fruit.FruitDatabase _fruitDatabase;

        private GameState _currentState = GameState.NotStarted;
        private Fruit.FruitObject _currentFruit;
        private int _score = 0;
        private int _comboCount = 0; // For combo scoring
        private int _mergeCount = 0; // Count of successful merges

        public GameState CurrentState => _currentState;
        public int Score => _score;

        private void Start()
        {
            // Initialize game
            ChangeState(GameState.NotStarted);
            
            // Ensure FruitDatabase is initialized
            if (_fruitDatabase != null)
            {
                // Force initialization by accessing a method that uses the dictionary
                var dummyData = _fruitDatabase.GetFruitData(FruitType.Cherry);
                Debug.Log("FruitDatabase initialized in GameManager.Start()");
            }
            else
            {
                Debug.LogError("FruitDatabase is not assigned in GameManager!");
            }
        }

        private void OnEnable()
        {
            EventBus<FruitMergeEvent>.Subscribe(OnFruitMerge);
            EventBus<GameStateChangedEvent>.Subscribe(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus<FruitMergeEvent>.Unsubscribe(OnFruitMerge);
            EventBus<GameStateChangedEvent>.Unsubscribe(OnGameStateChanged);
        }

        /// <summary>
        /// Start a new game.
        /// </summary>
        public void StartGame()
        {
            _score = 0;
            _comboCount = 0;
            _mergeCount = 0;
            ChangeState(GameState.Playing);
            SpawnNewFruit();
        }

        /// <summary>
        /// Pause the game.
        /// </summary>
        public void PauseGame()
        {
            if (_currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
        }

        /// <summary>
        /// Resume the game from pause.
        /// </summary>
        public void ResumeGame()
        {
            if (_currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
            }
        }

        /// <summary>
        /// End the current game.
        /// </summary>
        public void EndGame()
        {
            ChangeState(GameState.GameOver);
        }

        /// <summary>
        /// Change the current game state and handle state transitions.
        /// </summary>
        /// <param name="newState">The state to change to.</param>
        private void ChangeState(GameState newState)
        {
            GameState previousState = _currentState;
            _currentState = newState;

            // Handle state transitions
            switch (newState)
            {
                case GameState.NotStarted:
                    // Reset game elements
                    break;
                case GameState.Playing:
                    // Enable game elements
                    break;
                case GameState.Paused:
                    // Pause game elements
                    break;
                case GameState.GameOver:
                    // Handle game over
                    Debug.Log("Game Over! Final Score: " + _score);
                    // Play game over sound effect
                    AudioManager.Instance?.PlayGameOverSfx();
                    // Save high score
                    SaveHighScore();
                    break;
            }

            // Notify about state change
            EventBus<GameStateChangedEvent>.Publish(new GameStateChangedEvent(newState, previousState));
        }

        /// <summary>
        /// Handle game state changed event.
        /// </summary>
        /// <param name="e">The game state changed event.</param>
        private void OnGameStateChanged(GameStateChangedEvent e)
        {
            // Handle specific state transitions if needed
        }

        /// <summary>
        /// Spawn a new fruit for the player to control.
        /// </summary>
        private void SpawnNewFruit()
        {
            if (_fruitSpawner != null && _currentState == GameState.Playing)
            {
                // Determine the next fruit type before spawning
                DetermineNextFruitType();
                
                _currentFruit = _fruitSpawner.SpawnFruit();
                if (_currentFruit == null)
                {
                    Debug.LogError("Failed to spawn new fruit!");
                }
                else
                {
                    // Play fruit drop sound effect
                    AudioManager.Instance?.PlayFruitDropSfx();
                    
                    // Check if there's enough space for the new fruit
                    if (!IsEnoughSpaceForFruit(_currentFruit))
                    {
                        // Not enough space, trigger game over
                        EndGame();
                    }
                }
            }
        }

        /// <summary>
        /// Determine the next fruit type to spawn based on game progression.
        /// </summary>
        private void DetermineNextFruitType()
        {
            // Start with a basic fruit
            FruitType nextFruitType = FruitType.Cherry;
            
            // Adjust the maximum fruit type based on merge count
            int adjustedMaxIndex = Mathf.Min(_maxFruitTypeIndex, _mergeCount / 5); // Increase max fruit type every 5 merges
            
            // Randomly select a fruit type within the allowed range
            int randomIndex = Random.Range(0, adjustedMaxIndex + 1);
            nextFruitType = (FruitType)randomIndex;
            
            // Set the next fruit type in the spawner
            if (_fruitSpawner != null)
            {
                _fruitSpawner.SetNextFruitType(nextFruitType);
            }
        }

        /// <summary>
        /// Check if there's enough space in the game field for a new fruit.
        /// </summary>
        /// <param name="fruit">The fruit to check space for.</param>
        /// <returns>True if there's enough space, false otherwise.</returns>
        private bool IsEnoughSpaceForFruit(FruitObject fruit)
        {
            if (_gameField == null || fruit == null)
                return true; // If we can't check, assume there's space

            // Get the fruit's radius
            float radius = fruit.GetComponent<CircleCollider2D>().radius;

            // Define the spawn area (a small area at the top center of the field)
            Vector2 spawnCenter = _fruitSpawner.transform.position;
            
            // Check if the spawn position is within the field bounds
            if (spawnCenter.x - radius < _gameField.position.x - _fieldWidth / 2 ||
                spawnCenter.x + radius > _gameField.position.x + _fieldWidth / 2 ||
                spawnCenter.y - radius < _gameField.position.y - _fieldHeight / 2 ||
                spawnCenter.y + radius > _gameField.position.y + _fieldHeight / 2)
            {
                return false; // Spawn position is outside the field bounds
            }

            // Check for overlapping colliders in the spawn area
            Collider2D[] overlappingColliders = Physics2D.OverlapBoxAll(
                spawnCenter, 
                new Vector2(radius * 2, radius * 2), 
                0f
            );

            // If there are overlapping colliders, there's not enough space
            return overlappingColliders.Length == 0;
        }

        /// <summary>
        /// Update the player's score.
        /// </summary>
        /// <param name="points">The points to add to the score.</param>
        public void AddScore(int points)
        {
            _score += points;
            // Notify about score change
            EventBus<ScoreChangedEvent>.Publish(new ScoreChangedEvent(_score, points));
        }

        /// <summary>
        /// Set the fruit database dependency.
        /// </summary>
        /// <param name="fruitDatabase">The fruit database to use.</param>
        public void SetFruitDatabase(Fruit.FruitDatabase fruitDatabase)
        {
            _fruitDatabase = fruitDatabase;
            
            // Also set it on the fruit spawner if it exists
            if (_fruitSpawner != null)
            {
                _fruitSpawner.SetFruitDatabase(fruitDatabase);
            }
        }

        /// <summary>
        /// Handle the fruit merge event.
        /// </summary>
        /// <param name="e">The fruit merge event.</param>
        private void OnFruitMerge(FruitMergeEvent e)
        {
            // Increase merge count
            _mergeCount++;
            
            // Increase combo count
            _comboCount++;
            
            // Add score for the merge
            int baseScore = e.Fruit1.ScoreValue;
            int comboBonus = (int)(baseScore * (_comboCount * 0.1f)); // 10% bonus per combo
            int totalScore = baseScore + comboBonus;
            AddScore(totalScore);

            // Play fruit merge sound effect based on fruit type
            PlayFruitMergeSfx(e.Fruit1.FruitType);

            // Get the next fruit type
            FruitType nextFruitType = e.Fruit1.FruitType; // Default to same type
            if (_fruitDatabase != null)
            {
                nextFruitType = _fruitDatabase.GetNextFruitType(e.Fruit1.FruitType);
            }
            
            // If this is the last evolution stage, don't create a new fruit
            if (nextFruitType == e.Fruit1.FruitType)
            {
                // Game win condition - player created a watermelon
                // For now, we'll just log it
                Debug.Log("Congratulations! You created a watermelon!");
            }
            else
            {
                // Create the new fruit at the midpoint between the two merged fruits, slightly above
                Vector3 mergePosition = (e.Fruit1.transform.position + e.Fruit2.transform.position) / 2f;
                mergePosition.y += 0.1f; // Lift the new fruit slightly
                SpawnNewFruitAtPosition(nextFruitType, mergePosition);
            }

            // Mark fruits for destruction
            e.Fruit1.MarkForDestruction();
            e.Fruit2.MarkForDestruction();

            // Destroy the fruits after a short delay for visual effect
            Destroy(e.Fruit1.gameObject, 0.1f);
            Destroy(e.Fruit2.gameObject, 0.1f);
            
            // Reset combo if no more merges happen within a short time
            CancelInvoke(nameof(ResetCombo));
            Invoke(nameof(ResetCombo), 1.0f);
        }

        /// <summary>
        /// Spawn a new fruit of a specific type at a specific position.
        /// </summary>
        /// <param name="fruitType">The type of fruit to spawn.</param>
        /// <param name="position">The position to spawn the fruit at.</param>
        private void SpawnNewFruitAtPosition(FruitType fruitType, Vector3 position)
        {
            if (_fruitDatabase != null)
            {
                // Get the fruit data
                FruitData data = _fruitDatabase.GetFruitData(fruitType);
                if (data != null)
                {
                    // Create a new empty GameObject with required components
                    GameObject fruitGO = new GameObject($"Fruit_{fruitType}");
                    fruitGO.transform.position = position;
                    
                    // Add required components
                    Rigidbody2D rb = fruitGO.AddComponent<Rigidbody2D>();
                    PolygonCollider2D pc = fruitGO.AddComponent<PolygonCollider2D>();
                    SpriteRenderer sr = fruitGO.AddComponent<SpriteRenderer>();
                    
                    // Add FruitObject component
                    FruitObject fruit = fruitGO.AddComponent<FruitObject>();
                    
                    if (fruit != null)
                    {
                        fruit.Initialize(data);
                        // Make sure the new fruit is not kinematic
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        
                        // Set additional physics properties to prevent sticking
                        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                        rb.linearDamping = 0.1f;
                        rb.angularDamping = 0.05f;
                        
                        // Force update the collider after initialization
                        pc.enabled = false;
                        pc.enabled = true;
                        
                        // Play fruit drop sound effect for the new fruit
                        AudioManager.Instance?.PlayFruitDropSfx();
                        
                        // Apply a small force to separate nearby fruits
                        SeparateNearbyFruits(fruit.gameObject, position);
                    }
                }
            }
        }
        
        /// <summary>
        /// Play the fruit merge sound effect based on fruit type.
        /// </summary>
        /// <param name="fruitType">The type of fruit that was merged.</param>
        private void PlayFruitMergeSfx(FruitType fruitType)
        {
            // Check if fruit database is available
            if (_fruitDatabase == null)
            {
                // Fallback to the default merge sound
                AudioManager.Instance?.PlayFruitMergeSfx();
                return;
            }
            
            // Get the fruit data for the merged fruit type
            FruitData data = _fruitDatabase.GetFruitData(fruitType);
            if (data != null && data.mergeSfx != null)
            {
                // Play the specific merge sound for this fruit type
                AudioManager.Instance?.PlaySfx(data.mergeSfx);
            }
            else
            {
                // Fallback to the default merge sound
                AudioManager.Instance?.PlayFruitMergeSfx();
            }
        }
        
        /// <summary>
        /// Apply a small force to nearby fruits to separate them.
        /// </summary>
        /// <param name="newFruit">The newly created fruit.</param>
        /// <param name="position">The position of the new fruit.</param>
        private void SeparateNearbyFruits(GameObject newFruit, Vector3 position)
        {
            // Define a small radius to check for nearby fruits
            float radius = 1.0f;
            
            // Find all colliders within the radius
            Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(position, radius);
            
            // Apply a small force to each nearby fruit
            foreach (Collider2D collider in nearbyColliders)
            {
                // Skip the newly created fruit itself
                if (collider.gameObject == newFruit)
                    continue;
                
                // Check if the collider is a fruit
                FruitObject nearbyFruit = collider.GetComponent<FruitObject>();
                if (nearbyFruit != null)
                {
                    // Calculate the direction from the new fruit to the nearby fruit
                    Vector2 direction = (collider.transform.position - newFruit.transform.position).normalized;
                    
                    // Apply a small force in that direction
                    Rigidbody2D nearbyRb = nearbyFruit.GetComponent<Rigidbody2D>();
                    if (nearbyRb != null)
                    {
                        nearbyRb.AddForce(direction * 2.0f, ForceMode2D.Impulse);
                    }
                }
            }
        }
        
        /// <summary>
        /// Reset the combo count.
        /// </summary>
        private void ResetCombo()
        {
            _comboCount = 0;
        }

        /// <summary>
        /// Save the high score using PlayerPrefs.
        /// </summary>
        private void SaveHighScore()
        {
            int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
            if (_score > currentHighScore)
            {
                PlayerPrefs.SetInt("HighScore", _score);
                PlayerPrefs.Save();
                Debug.Log("New high score saved: " + _score);
            }
        }

        /// <summary>
        /// Trigger game over from the game over line.
        /// </summary>
        public void TriggerGameOverFromLine()
        {
            EndGame();
        }
    }
}