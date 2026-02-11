using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Necessary for UI Text

public class BallController : MonoBehaviour
{
    public float initialSpeed = 10f;
    public float speedIncrease = 0.2f;  
    public Text playerText;
    public Text opponentText;
    
    private int hitCounter;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Invoke("StartBall", 2f);
    }

    private void FixedUpdate()
    {
        // Clamps velocity to prevent it from going infinitely fast
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, initialSpeed + (speedIncrease * hitCounter));
    }

    private void StartBall()
    {
        // Moves the ball to the left initially
        rb.linearVelocity = new Vector2(-1, 0) * (initialSpeed + speedIncrease * hitCounter);
    }

    private void RestartBall()
    {
        rb.linearVelocity = new Vector2(0, 0);
        transform.position = new Vector2(0, 0);
        hitCounter = 0;
        Invoke("StartBall", 2f);
    }

    private void PlayerBounce(Transform obj)
    {
        hitCounter++;

        Vector2 ballPosition = transform.position;
        Vector2 playerPosition = obj.position;

        float xDirection;
        float yDirection;

        // Determine Left/Right bounce direction
        if (transform.position.x > 0) {
            xDirection = -1;
        } else {
            xDirection = 1;
        }

        // Calculate angle based on where it hit the paddle
        yDirection = (ballPosition.y - playerPosition.y) / obj.GetComponent<Collider2D>().bounds.size.y;

        // Prevent stuck horizontal movement
        if (yDirection == 0) {
            yDirection = 0.25f;
        }

        rb.linearVelocity = new Vector2(xDirection, yDirection) * (initialSpeed + (speedIncrease * hitCounter));
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "PaddleA" || other.gameObject.name == "PaddleB")
        {
            PlayerBounce(other.transform);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Score logic
        if (transform.position.x > 0) 
        {
            // Ball passed Opponent -> Player Scores
            RestartBall();
            playerText.text = (int.Parse(playerText.text) + 1).ToString();
        }
        else if (transform.position.x < 0)
        {
            // Ball passed Player -> Opponent Scores
            RestartBall();
            opponentText.text = (int.Parse(opponentText.text) + 1).ToString();
        }
    }
}