using UnityEngine;

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// System responsible for spawning fruits at the top of the game field.
    /// </summary>
    public class FruitSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private GameObject _fruitPrefab;

        [Header("Dependencies")]
        [SerializeField] private FruitDatabase _fruitDatabase;

        [Header("Gameplay Settings")]
        [SerializeField] private bool _useRandomFruit = true; // If true, spawn random fruits. If false, always spawn cherries.
        [SerializeField] private int _maxFruitTypeIndex = 3; // Maximum fruit type index for random spawning (e.g., 3 = Lemon)

        private FruitType _nextFruitType;

        public GameObject FruitPrefab => _fruitPrefab;

        private void Start()
        {
            // Start with the smallest fruit
            _nextFruitType = FruitType.Cherry;
        }

        /// <summary>
        /// Spawn a new fruit at the spawn point.
        /// </summary>
        /// <returns>The spawned fruit object.</returns>
        public FruitObject SpawnFruit()
        {
            if (_fruitPrefab == null || _spawnPoint == null)
            {
                Debug.LogError("FruitSpawner is missing required references.");
                return null;
            }

            if (_fruitDatabase == null)
            {
                Debug.LogError("FruitSpawner is missing FruitDatabase reference.");
                return null;
            }

            GameObject fruitGO = Instantiate(_fruitPrefab, _spawnPoint.position, Quaternion.identity);
            FruitObject fruit = fruitGO.GetComponent<FruitObject>();

            if (fruit != null)
            {
                FruitData data = _fruitDatabase.GetFruitData(_nextFruitType);
                if (data != null)
                {
                    fruit.Initialize(data);
                }
                else
                {
                    Debug.LogError($"Failed to get data for fruit type: {_nextFruitType}");
                }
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
        }

        /// <summary>
        /// Set the type of fruit to spawn next.
        /// </summary>
        /// <param name="type">The fruit type to spawn next.</param>
        public void SetNextFruitType(FruitType type)
        {
            _nextFruitType = type;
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