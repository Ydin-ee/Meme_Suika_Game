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
    [RequireComponent(typeof(Rigidbody2D), typeof(PolygonCollider2D), typeof(SpriteRenderer))]
    public class FruitObject : MonoBehaviour
    {
        [Header("Fruit Data")]
        [SerializeField] private FruitData _fruitData;

        private Rigidbody2D _rigidbody;
        private PolygonCollider2D _collider;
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
            _collider = GetComponent<PolygonCollider2D>();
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
            Debug.Log($"Initializing fruit with data: {fruitData?.fruitName} (Type: {fruitData?.fruitType})");
            _fruitData = fruitData;
            UpdateVisuals();
            UpdatePhysics();
            Debug.Log($"Successfully initialized fruit: {fruitData?.fruitName}");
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

            // Update the polygon collider to match the new sprite
            UpdateCollider();

            // Note: PolygonCollider2D typically uses the sprite's mesh for its shape,
            // so we don't directly set a 'radius' like CircleCollider2D.
            // If you need to adjust the size, you might need to scale the GameObject
            // or modify the sprite's pivot/rect.
            // The collider will automatically update its shape based on the assigned sprite.
        }

        /// <summary>
        /// Update the polygon collider to match the current sprite.
        /// </summary>
        private void UpdateCollider()
        {
            if (_collider != null && _spriteRenderer != null && _spriteRenderer.sprite != null)
            {
                // Force the polygon collider to update its path based on the current sprite
                _collider.enabled = false;
                _collider.enabled = true;
                Debug.Log("Updated polygon collider path based on sprite");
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
            Debug.Log("OnCollisionEnter2D called");
            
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
                Debug.Log($"Collision with fruit: {otherFruit.FruitType}, My type: {this.FruitType}");
                
                // Check if both fruits are of the same type and have landed
                if (this.FruitType == otherFruit.FruitType && this.HasLanded && otherFruit.HasLanded)
                {
                    Debug.Log("Fruits are of the same type and have landed, merging...");
                    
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