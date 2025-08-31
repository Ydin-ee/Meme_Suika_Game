using UnityEngine;
using UnityEngine.InputSystem; // For new Unity Input System
using WatermelonGame.Audio; // For AudioManager

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// System responsible for spawning fruits at the top of the game field.
    /// </summary>
    public class FruitSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private float _minX = -4f; // Minimum X position
        [SerializeField] private float _maxX = 4f;  // Maximum X position
        [SerializeField] private Transform _nextFruitPreview; // Preview of the next fruit

        [Header("Dependencies")]
        [SerializeField] private FruitDatabase _fruitDatabase;

        [Header("Gameplay Settings")]
        [SerializeField] private bool _useRandomFruit = true; // If true, spawn random fruits. If false, always spawn cherries.
        [SerializeField] private int _maxFruitTypeIndex = 3; // Maximum fruit type index for random spawning (e.g., 3 = Lemon)
        [SerializeField] private float _clickDelay = 0.1f; // Delay between clicks to prevent rapid spawning

        private FruitType _nextFruitType;
        private Camera _mainCamera;
        private float _fixedY; // Fixed Y position
        private float _lastClickTime; // Time of the last click

        private void Start()
        {
            // Start with the smallest fruit
            _nextFruitType = FruitType.Cherry;
            
            // Get the main camera
            _mainCamera = Camera.main;
            
            // Store the initial Y position
            if (_spawnPoint != null)
            {
                _fixedY = _spawnPoint.position.y;
            }
            
            // Show the preview of the next fruit
            UpdateNextFruitPreview();
            
            // Initialize last click time
            _lastClickTime = -_clickDelay;
        }

        private void Update()
        {
            // Follow mouse movement on X axis
            FollowMouseX();
            
            // Check for left mouse button click
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Debug.Log("Mouse left button was pressed");
                // Check if enough time has passed since the last click
                if (Time.time - _lastClickTime >= _clickDelay)
                {
                    Debug.Log("Spawning random fruit");
                    SpawnRandomFruit();
                    _lastClickTime = Time.time;
                }
                else
                {
                    Debug.Log($"Click delay not passed. Time since last click: {Time.time - _lastClickTime}");
                }
            }
        }

        /// <summary>
        /// Move the spawner to follow the mouse's X position
        /// </summary>
        private void FollowMouseX()
        {
            if (_mainCamera != null && _spawnPoint != null)
            {
                // Get mouse position in world coordinates
                Vector3 mousePosition = _mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                
                // Keep the Y position fixed and update only the X position
                Vector3 newPosition = new Vector3(
                    Mathf.Clamp(mousePosition.x, _minX, _maxX), // Clamp X position within bounds
                    _fixedY, // Keep the original Y position
                    _spawnPoint.position.z // Keep the original Z position
                );
                
                _spawnPoint.position = newPosition;
                
                // Also update the preview position if it exists
                if (_nextFruitPreview != null)
                {
                    _nextFruitPreview.position = newPosition;
                }
            }
        }

        /// <summary>
        /// Spawn a random fruit based on max fruit type index.
        /// </summary>
        private void SpawnRandomFruit()
        {
            Debug.Log("SpawnRandomFruit called");
            if (_spawnPoint == null || _fruitDatabase == null)
            {
                Debug.LogError("FruitSpawner is missing required references.");
                return;
            }

            // Use the next fruit type for spawning
            FruitType fruitType = _nextFruitType;

            Debug.Log($"Spawning random fruit: {fruitType} ({(int)fruitType})");

            // Create a new empty GameObject with required components
            GameObject fruitGO = new GameObject($"Fruit_{fruitType}");
            fruitGO.transform.position = _spawnPoint.position;

            // Add required components
            Rigidbody2D rb = fruitGO.AddComponent<Rigidbody2D>();
            PolygonCollider2D pc = fruitGO.AddComponent<PolygonCollider2D>();
            SpriteRenderer sr = fruitGO.AddComponent<SpriteRenderer>();

            // Add FruitObject component
            FruitObject fruit = fruitGO.AddComponent<FruitObject>();

            if (fruit != null)
            {
                // Get the fruit data
                FruitData data = _fruitDatabase.GetFruitData(fruitType);
                if (data != null)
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

                    Debug.Log($"Successfully spawned {fruitType} fruit");
                    
                    // Play fruit drop sound effect
                    if (AudioManager.Instance != null)
                    {
                        Debug.Log("Playing fruit drop SFX");
                        AudioManager.Instance.PlayFruitDropSfx();
                    }
                    else
                    {
                        Debug.LogError("AudioManager instance is null");
                    }
                }
            }
            
            // Determine the next fruit type and update preview
            DetermineNextFruitType();
        }

        /// <summary>
        /// Update the preview of the next fruit
        /// </summary>
        private void UpdateNextFruitPreview()
        {
            if (_nextFruitPreview != null && _fruitDatabase != null)
            {
                // Get the fruit data for the next fruit type
                FruitData data = _fruitDatabase.GetFruitData(_nextFruitType);
                if (data != null)
                {
                    // Get or add SpriteRenderer to the preview
                    SpriteRenderer previewRenderer = _nextFruitPreview.GetComponent<SpriteRenderer>();
                    if (previewRenderer == null)
                    {
                        previewRenderer = _nextFruitPreview.gameObject.AddComponent<SpriteRenderer>();
                    }
                    
                    // Set the sprite
                    previewRenderer.sprite = data.sprite;
                    
                    // Apply scale from fruit data
                    _nextFruitPreview.localScale = data.scale;
                    
                    // Make it semi-transparent to indicate it's a preview
                    previewRenderer.color = new Color(1, 1, 1, 0.7f);
                }
            }
        }

        /// <summary>
        /// Spawn a new fruit at the spawn point.
        /// </summary>
        /// <returns>The spawned fruit object.</returns>
        public FruitObject SpawnFruit()
        {
            Debug.Log($"SpawnFruit called. _nextFruitType: {_nextFruitType} ({(int)_nextFruitType})");

            if (_spawnPoint == null)
            {
                Debug.LogError("FruitSpawner is missing required references.");
                return null;
            }

            if (_fruitDatabase == null)
            {
                Debug.LogError("FruitSpawner is missing FruitDatabase reference.");
                return null;
            }

            Debug.Log($"Instantiating fruit object at position: {_spawnPoint.position}");

            // Create a new empty GameObject with required components
            GameObject fruitGO = new GameObject("Fruit");
            fruitGO.transform.position = _spawnPoint.position;

            // Add required components
            Rigidbody2D rb = fruitGO.AddComponent<Rigidbody2D>();
            PolygonCollider2D pc = fruitGO.AddComponent<PolygonCollider2D>();
            SpriteRenderer sr = fruitGO.AddComponent<SpriteRenderer>();

            // Add FruitObject component
            FruitObject fruit = fruitGO.AddComponent<FruitObject>();

            if (fruit != null)
            {
                Debug.Log($"Successfully created fruit object. Getting data for {_nextFruitType}...");
                FruitData data = _fruitDatabase.GetFruitData(_nextFruitType);
                if (data != null)
                {
                    Debug.Log($"Successfully got fruit data. Initializing...");
                    fruit.Initialize(data);
                    
                    // Set additional physics properties to prevent sticking
                    rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                    rb.linearDamping = 0.1f;
                    rb.angularDamping = 0.05f;

                    // Force update the collider after initialization
                    pc.enabled = false;
                    pc.enabled = true;

                    Debug.Log($"Successfully initialized {_nextFruitType} fruit");
                }
                else
                {
                    Debug.LogError($"Failed to get data for fruit type: {_nextFruitType}");
                }
            }
            else
            {
                Debug.LogError("Failed to add FruitObject component to instantiated object!");
            }

            // Set the next fruit type for the next spawn
            DetermineNextFruitType();

            return fruit;
        }

        /// <summary>
        /// Determine what the next fruit type should be.
        /// </summary>
        private void DetermineNextFruitType()
        {
            if (_useRandomFruit)
            {
                // Randomly select a fruit type within the allowed range
                int randomIndex = Random.Range(0, _maxFruitTypeIndex + 1);
                _nextFruitType = (FruitType)randomIndex;
            }
            else
            {
                // For now, we'll just keep it as cherry
                // In a more advanced implementation, this could be based on game progression
                _nextFruitType = FruitType.Cherry;
            }
            
            // Update the next fruit preview
            UpdateNextFruitPreview();
        }

        /// <summary>
        /// Set the type of fruit to spawn next.
        /// </summary>
        /// <param name="type">The fruit type to spawn next.</param>
        public void SetNextFruitType(FruitType type)
        {
            _nextFruitType = type;
            UpdateNextFruitPreview();
        }

        /// <summary>
        /// Set the fruit database dependency.
        /// </summary>
        /// <param name="fruitDatabase">The fruit database to use.</param>
        public void SetFruitDatabase(FruitDatabase fruitDatabase)
        {
            _fruitDatabase = fruitDatabase;
        }
    }
}