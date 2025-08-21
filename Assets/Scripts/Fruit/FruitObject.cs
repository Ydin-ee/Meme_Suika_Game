using UnityEngine;
using Core.EventBus;
using WatermelonGame.Game.Events;
using WatermelonGame.Audio;

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// MonoBehaviour for fruit objects in the game.
    /// Handles physics, visuals, and interaction with other fruits.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public class FruitObject : MonoBehaviour
    {
        [Header("Fruit Data")]
        [SerializeField] private FruitData _fruitData;

        private Rigidbody2D _rigidbody;
        private CircleCollider2D _collider;
        private SpriteRenderer _spriteRenderer;
        private FruitDragHandler _dragHandler;

        private bool _isFalling = true;
        private bool _hasLanded = false;
        private bool _isMerging = false; // Flag to prevent multiple merges

        public FruitType FruitType => _fruitData ? _fruitData.fruitType : FruitType.Cherry; // Default to Cherry if no data
        public bool IsFalling => _isFalling;
        public bool HasLanded => _hasLanded;
        public bool IsMerging => _isMerging;
        public int ScoreValue => _fruitData ? _fruitData.scoreValue : 0;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CircleCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _dragHandler = GetComponent<FruitDragHandler>();
        }

        private void Start()
        {
            UpdateVisuals();
        }

        /// <summary>
        /// Initialize the fruit with its data.
        /// </summary>
        /// <param name="fruitData">The data for this fruit.</param>
        public void Initialize(FruitData fruitData)
        {
            _fruitData = fruitData;
            UpdateVisuals();
            UpdatePhysics();
        }

        /// <summary>
        /// Update the fruit's visuals based on its data.
        /// </summary>
        private void UpdateVisuals()
        {
            if (_fruitData != null && _spriteRenderer != null)
            {
                _spriteRenderer.sprite = _fruitData.sprite;
            }

            if (_fruitData != null && _collider != null)
            {
                _collider.radius = _fruitData.radius;
            }
        }

        /// <summary>
        /// Update the fruit's physics properties based on its data.
        /// </summary>
        private void UpdatePhysics()
        {
            if (_fruitData != null && _rigidbody != null)
            {
                _rigidbody.mass = _fruitData.mass;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // When the fruit collides with something, it's no longer falling
            if (_isFalling)
            {
                _isFalling = false;
                // Add a small delay before marking as landed to ensure it's fully settled
                Invoke(nameof(MarkAsLanded), 0.1f);
            }

            // Check if we collided with another fruit
            FruitObject otherFruit = collision.gameObject.GetComponent<FruitObject>();
            if (otherFruit != null && !otherFruit.IsMerging && !this.IsMerging)
            {
                // Check if both fruits are of the same type and have landed
                if (this.FruitType == otherFruit.FruitType && this.HasLanded && otherFruit.HasLanded)
                {
                    // Prevent further collisions during merge
                    _isMerging = true;
                    otherFruit._isMerging = true;

                    // Notify the game manager about the collision for synthesis
                    EventBus<FruitMergeEvent>.Publish(new FruitMergeEvent(this, otherFruit));
                }
            }
        }

        private void MarkAsLanded()
        {
            _hasLanded = true;
        }

        /// <summary>
        /// Check if this fruit is touching another fruit of the same type.
        /// </summary>
        /// <param name="other">The other fruit to check against.</param>
        /// <returns>True if touching the same fruit type, false otherwise.</returns>
        public bool IsTouchingSameFruitType(FruitObject other)
        {
            // Simple check - if they're both landed and of the same type
            return this.HasLanded && other.HasLanded && 
                   this.FruitType == other.FruitType &&
                   this != other; // Make sure it's not the same object
        }

        /// <summary>
        /// Mark this fruit for destruction after merging.
        /// </summary>
        public void MarkForDestruction()
        {
            _isMerging = true;
            // Disable collider to prevent further collisions
            if (_collider != null)
            {
                _collider.enabled = false;
            }
        }
    }
}