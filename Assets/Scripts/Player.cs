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

    public static Player Instance {get; private set;} 
    // Start is called before the first frame update
    
    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        // Ensure that only one instance exists
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Destroy duplicates
        }
    }
    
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
            
            bool jumping = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumping)
            {
                Jump();
            }
        }

        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(moveRight ? speed : -speed, rb.velocity.y);
    }
}