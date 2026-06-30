using UnityEngine;
using UnityEngine.InputSystem;

public class dragndropjackets : MonoBehaviour
{
    private Camera _mainCamera;
    private Rigidbody2D _rb;
    private bool _isDragging = false;
    private Vector3 _offset;
    private Vector3 _startPosition;
    public GameObject jacketslot;
    public LayerMask LayersToHit;
    private jacketslot _currentSlot;

    void Start()
    {
        _mainCamera = Camera.main;
        _rb = GetComponent<Rigidbody2D>();
        _startPosition = transform.position;
    }

    void Update()
    {
        if (Touchscreen.current != null)
        {
            HandleTouch();
        }
    }

    private void HandleTouch()
    {
        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            TryStartDrag(touch.position.ReadValue());
        }

        if (_isDragging && touch.press.isPressed)
        {
            DragTo(touch.position.ReadValue());
        }

        if (touch.press.wasReleasedThisFrame && _isDragging)
        {
            Drop();
        }
    }

    private void TryStartDrag(Vector2 screenPosition)
    {

        // Convert screen position to world position
        Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;

        // Create a ray from the camera through the tap point
        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

        // Cast the ray in 2D
        // - ray.origin    = where the ray starts (camera world position)
        // - ray.direction = which direction the ray travels
        // - Mathf.Infinity = how far the ray goes (no limit)
        RaycastHit2D hit = Physics2D.Raycast(
            ray.origin,
            ray.direction,
            Mathf.Infinity
        );


        if (hit && hit.collider.gameObject == gameObject)
        {
            _isDragging = true;
            _offset = transform.position - worldPosition;
            if (_currentSlot != null)
            {
                _currentSlot.SetSlotNotOccupied();
                _currentSlot = null;
            }


            Debug.Log("Started dragging: " + gameObject.name);
        }
    }

    private void DragTo(Vector2 screenPosition)
    {
        Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = 0f;

        // MovePosition respects collisions — won't push through other objects
        _rb.MovePosition(worldPosition + _offset);
    }

    private void Drop()
    {
        TrySnapToSlot();
        _isDragging = false;
        Debug.Log("Dropped: " + gameObject.name + " at " + transform.position);
        
    }

    private void TrySnapToSlot()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.5f);

    foreach (var col in hits)
    {
        jacketslot slot = col.GetComponent<jacketslot>();

        if (slot != null && !slot.IsSlotOccupied())
        {
            _rb.MovePosition(slot.transform.position);
            slot.OccupySlot();

           _currentSlot = slot;

           GameManager.Instance.UpdateGameState(GameManager.GameState.Neutral);
           AudioManager.Instance.playDropSound();

            Debug.Log("Snapped into slot!");
            return;
        }
    }

    // No slot found → go back
    _rb.MovePosition(_startPosition);
    Debug.Log("No slot, returning");
}
}
