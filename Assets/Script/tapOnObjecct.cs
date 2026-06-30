using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class tapOnObjecct : MonoBehaviour
{

    private Camera _mainCamera;
    private Rigidbody2D rb;
    public GameObject pants;
    


    void Start()
    {
        _mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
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
        Debug.Log("[Raycast] Tapped On: " +gameObject.name);
        pants.SetActive(true);
        GetComponent<SpriteRenderer>().enabled = false;

        AudioManager.Instance.playTapSound();
        GameManager.Instance.UpdateGameState(GameManager.GameState.Folding);

    }
}
