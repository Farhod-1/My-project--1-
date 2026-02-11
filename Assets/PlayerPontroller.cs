using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f; 
    public bool isPlayerA = false; 
    public GameObject circle; // Drag the Ball here

    private Rigidbody2D rb;
    private Vector2 playerMovement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isPlayerA)
        {
            PaddleAController();
        }
        else
        {
            PaddleBController();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = playerMovement * speed;
    }

    private void PaddleAController()
    {
        // Simple input for Player A
        playerMovement = new Vector2(0, Input.GetAxis("Vertical"));
    }

    private void PaddleBController()
    {
        // Logic for Opponent (AI)
        // Checks if ball is higher than paddle + 0.5 offset
        if (circle.transform.position.y > transform.position.y + 0.5f)
        {
            playerMovement = new Vector2(0, 1);
        }
        // Checks if ball is lower than paddle - 0.5 offset
        else if (circle.transform.position.y < transform.position.y - 0.5f)
        {
            playerMovement = new Vector2(0, -1);
        }
        else
        {
            playerMovement = new Vector2(0, 0);
        }
    }
}