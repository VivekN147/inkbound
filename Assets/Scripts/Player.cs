using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of movement
    [SerializeField] private float jumpVelocity = 20f;
    [SerializeField] private bool manualControl = true;

    private Vector2 startPosition;

    private bool moveRight = true;

    private Rigidbody2D rb;

    void Start()
    {
        startPosition = transform.position;
        // Get the Rigidbody2D component attached to the player object
        rb = GetComponent<Rigidbody2D>();
        // Tween.ScaleX(transform, endValue: 5.5f, duration: 10.0f, ease: Ease.InOutCubic);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpVelocity);
    }

    void Respawn()
    {
        transform.position = startPosition;
    }
    
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, -Vector3.up, 0.1f);
    }

    void Update()
    {
        if (manualControl) {
            // Get input for horizontal movement (A = -1, D = 1, no input = 0)
            float moveInput = Input.GetAxisRaw("Horizontal");
            if (moveInput > 0)
            {
                moveRight = true;
            }
            else if (moveInput < 0)
            {
                moveRight = false;
            }
            
            bool jumping = Input.GetKeyDown("space") || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumping)
            {
                Jump();
            }
        }

        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(moveRight ? speed : -speed, rb.velocity.y);
    }
}