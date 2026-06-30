using UnityEngine;
using UnityEngine.InputSystem;

public class tap : MonoBehaviour
{
    [SerializeField]private float speed = 5f;
    [SerializeField]private GameObject hint;
    [SerializeField] private Animator uiAnimator;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Debug.Log("Tapped hint");
            hint.SetActive(false); 
            uiAnimator.SetBool("pressed",false);
    

            
        }


    }
}
