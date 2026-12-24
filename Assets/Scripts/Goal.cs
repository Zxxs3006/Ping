using UnityEngine;

public class Goal : MonoBehaviour
{
    public static int goal = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goal = 0;
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle()
        {
            fontStyle = FontStyle.Bold,
            fontSize = 30
        };
        style.normal.textColor = Color.white;

        if (goal >= 15)
        {
            GUI.Label(new Rect(Screen.width / 2 - 80, 150, 500, 0), "You Win!", style);
        }
        GUI.Label(new Rect(Screen.width / 2 - 80, 10, 300, 60), "Goal: " + goal, style);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        goal = goal + 1;
        Debug.Log("Goal: " + goal);
        collision.rigidbody.linearVelocityX *= 1.3f;
    }
}