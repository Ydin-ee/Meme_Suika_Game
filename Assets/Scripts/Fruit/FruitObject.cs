using UnityEngine;
using Core.EventBus;
using WatermelonGame.Game.Events;
using WatermelonGame.Audio;
using System.Collections.Generic;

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
            
            // Apply scale from fruit data
            if (_fruitData != null)
            {
                transform.localScale = _fruitData.scale;
            }
            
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
                Sprite sprite = _spriteRenderer.sprite;
                
                // Try to use the physics shape data from the sprite
                if (sprite.GetPhysicsShapeCount() > 0)
                {
                    List<Vector2> path = new List<Vector2>();
                    sprite.GetPhysicsShape(0, path);
                    _collider.SetPath(0, path.ToArray());
                    Debug.Log("Updated polygon collider path based on sprite physics shape");
                }
                else
                {
                    // Use FruitData radius if available, otherwise fallback to sprite bounds
                    float radius;
                    if (_fruitData != null && _fruitData.radius > 0)
                    {
                        radius = _fruitData.radius;
                    }
                    else
                    {
                        Bounds bounds = sprite.bounds;
                        radius = Mathf.Min(bounds.extents.x, bounds.extents.y) * 0.8f;
                    }
                    
                    List<Vector2> points = new List<Vector2>();
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = (2 * Mathf.PI * i) / 8;
                        points.Add(new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
                    }
                    
                    _collider.SetPath(0, points.ToArray());
                    Debug.Log($"Updated polygon collider path with radius: {radius}");
                }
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
                // Add drag to make the movement more natural
                _rigidbody.linearDamping = 0.1f;
                _rigidbody.angularDamping = 0.05f;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            HandleCollision(collision);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            HandleCollision(collision);
        }

        private void HandleCollision(Collision2D collision)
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
                // Check if both fruits are of the same type
                // Removed the HasLanded condition to allow merging even if fruits are still settling
                if (this.FruitType == otherFruit.FruitType)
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