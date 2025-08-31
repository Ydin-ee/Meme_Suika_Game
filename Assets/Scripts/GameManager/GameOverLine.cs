using UnityEngine;
using System.Collections.Generic;

namespace WatermelonGame.Game
{
    /// <summary>
    /// Represents the game over line that triggers game over when fruits pass above it.
    /// </summary>
    public class GameOverLine : MonoBehaviour
    {
        [Header("Game Over Settings")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private LayerMask _fruitLayerMask;
        [SerializeField] private float _gameOverDelay = 5.0f; // Delay before game over when fruit is above the line

        // Dictionary to store the time when each fruit entered the trigger
        private Dictionary<Fruit.FruitObject, float> _fruitEnterTimes = new Dictionary<Fruit.FruitObject, float>();

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check if the object that entered is a fruit
            if ((_fruitLayerMask & (1 << other.gameObject.layer)) != 0)
            {
                Fruit.FruitObject fruit = other.GetComponent<Fruit.FruitObject>();
                // If it's a fruit, start tracking time
                if (fruit != null)
                {
                    _fruitEnterTimes[fruit] = Time.time;
                    Debug.Log($"Fruit {fruit.FruitType} entered game over zone at {Time.time}");
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            // Check if the object that exited is a fruit
            if ((_fruitLayerMask & (1 << other.gameObject.layer)) != 0)
            {
                Fruit.FruitObject fruit = other.GetComponent<Fruit.FruitObject>();
                // If it's a fruit, stop tracking time
                if (fruit != null && _fruitEnterTimes.ContainsKey(fruit))
                {
                    _fruitEnterTimes.Remove(fruit);
                    Debug.Log($"Fruit {fruit.FruitType} exited game over zone at {Time.time}");
                }
            }
        }

        private void Update()
        {
            // Check if any fruit has been above the line for too long
            List<Fruit.FruitObject> fruitsToRemove = new List<Fruit.FruitObject>();
            foreach (var kvp in _fruitEnterTimes)
            {
                Fruit.FruitObject fruit = kvp.Key;
                float enterTime = kvp.Value;

                // Check if the fruit is still above the line (still in the trigger)
                if (fruit != null && fruit.HasLanded)
                {
                    // Check if enough time has passed
                    if (Time.time - enterTime >= _gameOverDelay)
                    {
                        // Notify the game manager to end the game
                        if (_gameManager != null)
                        {
                            Debug.Log($"Game over triggered by fruit {fruit.FruitType} staying above line for {_gameOverDelay} seconds");
                            _gameManager.TriggerGameOverFromLine();
                        }
                        // Mark this fruit for removal from the dictionary after the loop
                        fruitsToRemove.Add(fruit);
                    }
                }
                else
                {
                    // If the fruit is no longer valid or has started falling, remove it
                    fruitsToRemove.Add(fruit);
                }
            }

            // Remove processed fruits from the dictionary
            foreach (var fruit in fruitsToRemove)
            {
                _fruitEnterTimes.Remove(fruit);
            }
        }
    }
}