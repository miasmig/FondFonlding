using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class swipe : MonoBehaviour
{
   [UnitHeaderInspectable("swipe settings")]
   [SerializeField] private float swipeThreshold = 50f;
   [SerializeField] private float moveDistance = 2f;
   [SerializeField] private GameObject prefold;
   [SerializeField] private GameObject Lfolded;
   [SerializeField] private GameObject Rfolded;

    private Vector2 _startPosition;
    private Vector2 _endPosition;
    private bool _isSwiping = false;
    private Rigidbody2D rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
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
            _startPosition = touch.position.ReadValue();
            _isSwiping = true;
        }

        if (touch.press.wasReleasedThisFrame && _isSwiping)
        {
            _endPosition = touch.position.ReadValue();
            _isSwiping = false;
            DetectSwipe();
        }
    }

    private void DetectSwipe()
    {
        Vector2 swipeDelta = _endPosition - _startPosition;

        // Check if swipe distance meets the threshold
        if (swipeDelta.magnitude < swipeThreshold)
        {
            Debug.Log("Too short — not a swipe");
            return;
        }

        // Determine direction based on which axis has more movement
        if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
        {
            // Horizontal swipe
            if (swipeDelta.x > 0)
                OnSwipeRight();
            else
                OnSwipeLeft();
        }
        else
        {
            // Vertical swipe
            if (swipeDelta.y > 0)
                OnSwipeUp();
            else
                OnSwipeDown();
        }
    }

    private void OnSwipeUp()
    {
        Debug.Log("Swiped UP");
       
    
    }

    private void OnSwipeDown()
    {
        Debug.Log("Swiped DOWN");
    }

    private void OnSwipeLeft()
    {
        Debug.Log("Swiped LEFT");
        prefold.SetActive(false);
        Lfolded.SetActive(true);
        AudioManager.Instance.playFoldingSound();
    }

    private void OnSwipeRight()
    {
        Debug.Log("Swiped RIGHT");
        prefold.SetActive(false);
        Rfolded.SetActive(true);
        AudioManager.Instance.playFoldingSound();
    }



}
