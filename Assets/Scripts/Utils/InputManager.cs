using UnityEngine;

namespace WatermelonGame.Input
{
    /// <summary>
    /// Manages player input for the game.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        [Header("Input Settings")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private LayerMask _fruitLayerMask;

        private Fruit.FruitDragHandler _currentDragHandler;

        private void Awake()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }
        }

        private void Update()
        {
            // Mouse input
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                OnPrimaryActionStarted(UnityEngine.Input.mousePosition);
            }
            else if (UnityEngine.Input.GetMouseButton(0) && _currentDragHandler != null)
            {
                OnPrimaryActionPerformed(UnityEngine.Input.mousePosition);
            }
            else if (UnityEngine.Input.GetMouseButtonUp(0) && _currentDragHandler != null)
            {
                OnPrimaryActionCanceled();
            }
        }

        private void OnPrimaryActionStarted(Vector2 screenPosition)
        {
            // Raycast to see if we hit a fruit
            Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
            
            if (Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity, _fruitLayerMask))
            {
                RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, _fruitLayerMask);
                if (hit.collider != null)
                {
                    Fruit.FruitDragHandler dragHandler = hit.collider.GetComponent<Fruit.FruitDragHandler>();
                    if (dragHandler != null)
                    {
                        _currentDragHandler = dragHandler;
                        _currentDragHandler.StartDrag(screenPosition);
                    }
                }
            }
        }

        private void OnPrimaryActionPerformed(Vector2 screenPosition)
        {
            if (_currentDragHandler != null)
            {
                // Update drag position
                _currentDragHandler.UpdateDrag(screenPosition);
            }
        }

        private void OnPrimaryActionCanceled()
        {
            if (_currentDragHandler != null)
            {
                // End drag
                _currentDragHandler.EndDrag();
                _currentDragHandler = null;
            }
        }
    }
}