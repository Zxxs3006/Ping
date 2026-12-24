using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{
    public float speed = 2;
    public float ramped_speed;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent <Rigidbody2D>();
        rb.linearVelocityX = -speed;
    }

    // Update is called once per frame
    void Update()
    {
        ramped_speed = Goal.goal * 0.5f;
        if (Goal.goal >= 15)
        {
            rb.simulated = false;
        }
        if (Keyboard.current.wKey.isPressed == false && Keyboard.current.sKey.isPressed == false)
        {
            rb.linearVelocityY = 0;
        }
        
        
        if (Keyboard.current.wKey.isPressed)
        {
            rb.linearVelocityY = speed + ramped_speed;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            rb.linearVelocityY = -speed - ramped_speed;
        }
    }
}
