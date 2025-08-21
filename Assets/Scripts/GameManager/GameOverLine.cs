using UnityEngine;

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

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check if the object that entered is a fruit
            if ((_fruitLayerMask & (1 << other.gameObject.layer)) != 0)
            {
                Fruit.FruitObject fruit = other.GetComponent<Fruit.FruitObject>();
                // If it's a fruit and it's landed (not falling), trigger game over
                if (fruit != null && fruit.HasLanded)
                {
                    // Notify the game manager to end the game
                    if (_gameManager != null)
                    {
                        _gameManager.EndGame();
                    }
                }
            }
        }
    }
}