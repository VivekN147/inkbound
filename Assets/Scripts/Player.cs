using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 25f; // Speed of movement
    [SerializeField] private float jumpVelocity = 60f;
    [SerializeField] private bool manualControl = true;
    [SerializeField] private bool canReloadScene = true;
    [SerializeField] private KeyCode reloadSceneButton = KeyCode.BackQuote;
    [SerializeField] private Animator animator;

    private float speedModifier = 1.0f;

    private Vector2 startPosition;

    private bool moveRight = true;

    private Rigidbody2D rb;

    public static Player Instance {get; private set;} 
    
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
        // Get the Rigidbody2D component attached to the player object
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        // Tween.ScaleX(transform, endValue: 5.5f, duration: 10.0f, ease: Ease.InOutCubic);
    }

    void OnEnable()
    {
        Word.OnWordCollide += HandleWordCategory;
    }

    void OnDisable()
    {
        Word.OnWordCollide -= HandleWordCategory;
    }

    // Method to reload the current scene
    public void ReloadCurrentScene()
    {
        // Get the active scene and reload it
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void HandleWordCategory(Word.WordCategory category)
    {
        if (category != Word.WordCategory.Normal) {
            Debug.Log("Player collided with category " + category);
        }
        switch (category)
        {
            case Word.WordCategory.Jump:
                Jump();
                break;
            case Word.WordCategory.Fast:
                SpeedUp();
                break;
            case Word.WordCategory.Slow:
                SlowDown();
                break;
        }
        // Other category-specific behaviors...
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpVelocity);
        animator.Play("Jumping");
    }
    void SpeedUp()
    {
        const float MAX_SPEED = 2.0f;
        const float SPEED_DURATION = 2.0f;
        Tween.StopAll(speedModifier);
        // Animate 'floatField' from 0 to 10 in 1 second
        Tween.Custom(
            speedModifier, 
            MAX_SPEED, 
            duration: 1.0f, 
            onValueChange: newVal => {speedModifier = newVal; Debug.Log(newVal);},
            ease: Ease.OutCubic
            )
        .Chain(
            Tween.Delay(SPEED_DURATION)
        .Chain(
            Tween.Custom(
                MAX_SPEED, 
                1.0f, 
                duration: 0.5f, 
                onValueChange: newVal => speedModifier = newVal,
                ease: Ease.InOutBack)));
    }
    void SlowDown()
    {
        const float MIN_SPEED = 0.6f;
        const float SLOW_DURATION = 2.0f;
        Tween.StopAll(speedModifier);
        // Animate 'floatField' from 0 to 10 in 1 second
        Tween.Custom(
            speedModifier, 
            MIN_SPEED, 
            duration: 1.0f, 
            onValueChange: newVal => speedModifier = newVal,
            ease: Ease.InOutSine)
        .Chain(
            Tween.Delay(SLOW_DURATION)
        .Chain(
            Tween.Custom(
                MIN_SPEED, 
                1.0f, 
                duration: 0.2f, 
                onValueChange: newVal => speedModifier = newVal,
                ease: Ease.InOutBack)));
    }

    public void Respawn()
    {
        transform.position = startPosition;
    }
    
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 4.1f);
    }

    void Update()
    {
        if (canReloadScene && Input.GetKeyDown(reloadSceneButton))
        {
            ReloadCurrentScene();
        }
        var speed = baseSpeed * speedModifier;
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
        if (rb.velocity.y < 0.1 && rb.velocity.y > -0.1 && animator.GetCurrentAnimatorStateInfo(0).IsName("Jumping"))
        {
            animator.Play("Landing");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // moveRight = !moveRight;
        if (other.CompareTag("DeathLayer")) {
            LevelManager.Instance.RestartLevel();
        }
    }
}