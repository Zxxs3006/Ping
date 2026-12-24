using UnityEngine;

public class PaddleFollowing : MonoBehaviour
{
    
    public bool is_left_paddle = true;
    private float speed = 1.5f;
    private float ramped_speed;
    public Transform ball;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        ramped_speed = Goal.goal * 0.3f;
        
        
        if (ball.position.y > transform.position.y)
        {
            rb.linearVelocityY = speed + ramped_speed;
        }
        if (ball.position.y < transform.position.y)
        {
            rb.linearVelocityY = -speed - ramped_speed;
        }
        if (is_left_paddle == true)
        {
            if (ball.position.x < transform.position.x)
            {
                rb.simulated = false;
            }
            else
                {
                rb.simulated = true;
                }
        }
        if (is_left_paddle == false)
        {
            if (ball.position.x > transform.position.x)
            {
                rb.simulated = false;
            }
            else
            {
                rb.simulated = true;
            }
        }   
    }
}