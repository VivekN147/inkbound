using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class ManualControl : MonoBehaviour
{
    public float speed = 5f; // Speed of movement

    private Rigidbody2D rb;

    void Start()
    {
        // Get the Rigidbody2D component attached to the player object
        rb = GetComponent<Rigidbody2D>();
        // Tween.ScaleX(transform, endValue: 5.5f, duration: 10.0f, ease: Ease.InOutCubic);
    }

    void Update()
    {
        // Get input for horizontal movement (A = -1, D = 1, no input = 0)
        float moveInput = Input.GetAxisRaw("Horizontal");

        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
    }
}

