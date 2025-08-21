using UnityEngine;
using UnityEngine.InputSystem;

namespace WatermelonGame.Fruit
{
    /// <summary>
    /// Handles dragging and dropping of a fruit object.
    /// </summary>
    [RequireComponent(typeof(FruitObject))]
    public class FruitDragHandler : MonoBehaviour
    {
        [Header("Drag Settings")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _dragSpeed = 1.0f;

        private FruitObject _fruitObject;
        private Rigidbody2D _rigidbody;
        private bool _isDragging = false;
        private Vector3 _dragOffset;

        private void Awake()
        {
            _fruitObject = GetComponent<FruitObject>();
            _rigidbody = GetComponent<Rigidbody2D>();
            
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }
        }

        private void OnEnable()
        {
            // Subscribe to input events
            // We'll implement this when we set up the input system
        }

        private void OnDisable()
        {
            // Unsubscribe from input events
            // We'll implement this when we set up the input system
        }

        /// <summary>
        /// Called when the player starts dragging the fruit.
        /// </summary>
        /// <param name="screenPosition">The screen position where the drag started.</param>
        public void StartDrag(Vector2 screenPosition)
        {
            if (_fruitObject.IsFalling || _fruitObject.HasLanded)
                return;

            _isDragging = true;
            
            // Make the fruit kinematic while dragging so it's not affected by physics
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
            
            // Calculate the offset between the fruit's position and the drag point
            Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPosition);
            worldPosition.z = 0; // Ensure z-coordinate is 0 for 2D
            _dragOffset = transform.position - worldPosition;
        }

        /// <summary>
        /// Called while the player is dragging the fruit.
        /// </summary>
        /// <param name="screenPosition">The current screen position of the drag.</param>
        public void UpdateDrag(Vector2 screenPosition)
        {
            if (!_isDragging)
                return;

            Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPosition);
            worldPosition.z = 0; // Ensure z-coordinate is 0 for 2D
            Vector3 targetPosition = worldPosition + _dragOffset;
            
            // Apply the new position with smoothing
            transform.position = Vector3.Lerp(transform.position, targetPosition, _dragSpeed * Time.deltaTime);
        }

        /// <summary>
        /// Called when the player releases the fruit.
        /// </summary>
        public void EndDrag()
        {
            if (!_isDragging)
                return;

            _isDragging = false;
            
            // Make the fruit dynamic so it's affected by physics again
            _rigidbody.bodyType = RigidbodyType2D.Dynamic;
            
            // Add a small downward force to start the falling
            _rigidbody.AddForce(Vector2.down * 0.1f, ForceMode2D.Impulse);
        }
    }
}