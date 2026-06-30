using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class dragndropspants : MonoBehaviour
{
    private Camera _mainCamera;
    private Rigidbody2D _rb;
    private bool _isDragging = false;
    private Vector3 _offset;
    private Vector3 _startPosition;
    public GameObject slot;
    private slot _currentSlot;
    private slot[] _occupiedSlots = new slot[2];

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

    private void TrySnapToSlot()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.5f);

    foreach (var col in hits)
    {
        slot firstSlot = col.GetComponent<slot>();

        if (firstSlot != null || firstSlot._isOccupied)
        continue;

        slot secondSlot = FindSlotAtPosition(firstSlot.gridPosition + Vector2Int.right);

        if (secondSlot != null && !secondSlot._isOccupied)

        {
            Vector3 middle = (firstSlot.transform.position + secondSlot.transform.position) / 2f;

            _rb.MovePosition(middle);

            firstSlot._isOccupied = true;
            secondSlot._isOccupied = true;

            _occupiedSlots[0] = firstSlot;
            _occupiedSlots[1] = secondSlot;


            return;
        }

        if (_occupiedSlots[0] != null)
        {
            foreach (var slot in _occupiedSlots)
            {
                if (slot != null) slot._isOccupied = false;
            }

            _occupiedSlots[0] = firstSlot;
            _occupiedSlots[1] = secondSlot;
            
        }
    
    }
     // No slot found → go back
    _rb.MovePosition(_startPosition);
    Debug.Log("No slot, returning");

}
    private slot FindSlotAtPosition(Vector2Int pos)
    {
        slot[] allSlots = FindObjectsOfType<slot>();
        foreach (var slot in allSlots)
        {
            if (slot.gridPosition == pos)
            return slot;
        }
        return null;
    

   
    }
    
}
