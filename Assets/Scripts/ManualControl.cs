using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;

public class ManualControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // Speed of movement
    [SerializeField] private float jumpVelocity = 200f;
    [SerializeField] private float gravity = 20f;
    [SerializeField] private bool manualControl = true;
    

    private bool moveRight = true;
    private float yVelocity = 0;

    private Rigidbody2D rb;

    void Start()
    {
        // Get the Rigidbody2D component attached to the player object
        rb = GetComponent<Rigidbody2D>();
        // Tween.ScaleX(transform, endValue: 5.5f, duration: 10.0f, ease: Ease.InOutCubic);
    }

    void Jump()
    {
        yVelocity = jumpVelocity;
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
            if (moveInput == 1)
            {
                moveRight = true;
            }
            else if (moveInput == -1)
            {
                moveRight = false;
            }
            
            bool jumping = Input.GetKeyDown("space") || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumping)
            {
                Jump();
            }
        }

        if (IsGrounded())
        {
            yVelocity = 0;
        }
        else
        {
            yVelocity = Math.Clamp(yVelocity-gravity*Time.deltaTime, -jumpVelocity, jumpVelocity);
        }
        
        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(moveRight ? speed : -speed, yVelocity);
    }
}

