using UnityEngine;
using UnityEngine.InputSystem;

public class dragndrop2grids : MonoBehaviour
{
    private Camera _mainCamera;
    private Rigidbody2D _rb;
    private bool _isDragging = false;
    private Vector3 _offset;
    private Vector3 _startPosition;
    public GameObject slot;
    private slot _currentSlot;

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


        if (hit != null && hit.collider.gameObject == gameObject)
        {
            _isDragging = true;
            _offset = transform.position - worldPosition;
            if (_currentSlot != null)
            {
                _currentSlot._isOccupied = false;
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

    private slot[] _occupiedSlots = new slot[2];

private void TrySnapToSlot()
{
    slot[] allSlots = FindObjectsOfType<slot>();

    foreach (var first in allSlots)
    {
        if (first._isOccupied) continue;

        foreach (var second in allSlots)
        {
            if (second == first || second._isOccupied) continue;

            //  Check if slots are next to each other
            float distance = Vector2.Distance(first.transform.position, second.transform.position);

            if (distance < 1.1f) // adjust based on your spacing
            {
                //  Check if object is near BOTH slots
                float distToFirst = Vector2.Distance(transform.position, first.transform.position);
                float distToSecond = Vector2.Distance(transform.position, second.transform.position);

                if (distToFirst < 1f && distToSecond < 1f)
                {
                    //  Snap to middle
                    Vector3 middle = (first.transform.position + second.transform.position) / 2f;
                    _rb.MovePosition(middle);

                    first._isOccupied = true;
                    second._isOccupied = true;

                    _occupiedSlots[0] = first;
                    _occupiedSlots[1] = second;

                    Debug.Log("Snapped to 2 slots!");
                    return;
                }
            }
        }
    }

    // fallback
    _rb.MovePosition(_startPosition);
}
}

