using UnityEngine;
using UnityEngine.InputSystem;

public class HintButton : MonoBehaviour
{
   private Camera _mainCamera;
    private Rigidbody2D rb;
    [SerializeField] private GameObject hint;
    [SerializeField] private Animator uiAnimator;
    void Start()
    {
        _mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool tappedThisFrame = false;
        Vector2 screenPosition = Vector2.zero;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            tappedThisFrame = true;
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (tappedThisFrame)
        {
            TryTap(screenPosition);
        }
    }

    private void TryTap(Vector2 screenPosition)
    {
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

        // Did the ray hit THIS object?
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            OnTapped();
        }
    }

    private void OnTapped()
    {
        Debug.Log("[Raycast] Tapped on: " + gameObject.name);
        uiAnimator.SetBool("pressed",true);
        hint.SetActive(true);
        Invoke("stopMoving",1);
        
    }

      private void stopMoving()
    {
        uiAnimator.SetBool("pressed",false);
    }

}
