using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine.SceneManagement;
using System.Net.Http.Headers;

public class Player : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 25f; // Speed of movement
    [SerializeField] private float jumpVelocity = 60f;
    [SerializeField] private float accelStrength = 5.0f;
    [SerializeField] private bool manualControl = true;
    [SerializeField] private bool canReloadScene = true;
    [SerializeField] private KeyCode reloadSceneButton = KeyCode.BackQuote;
    [SerializeField] private Animator animator;

    private bool touchingMap = false;
    private bool touchingWord = false;
    [SerializeField] private float currentSpeed;

    [SerializeField]
    private float spawnSpeed = 1.0f;
    private float speedModifier = 1.0f;
    private float goalModifier = 1.0f;
    [SerializeField]private bool moveRight = true;
    private bool testing = false;



    private Vector2 startPosition;
    private float conditionTimer = 0f;
    private float oldX;
    private float newX;
    [SerializeField] private float xPos;


    private Rigidbody2D rb;
    private Sequence speed_tween;

    public static Player Instance {get; private set;}
    public static event Action<Player> OnPlayerDead;
    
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
        LevelManager.Instance.RestartLevel();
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
        const float SPEED_DURATION = 20.0f;

        if (speed_tween.isAlive) {
            speed_tween.Stop();
        }

        speed_tween = Tween.Custom(
            goalModifier, 
            MAX_SPEED * spawnSpeed, 
            duration: 0.1f, 
            onValueChange: newVal => {goalModifier = newVal;},
            ease: Ease.OutCubic
            )
        .Chain(
            Tween.Delay(SPEED_DURATION)
        .Chain(
            Tween.Custom(
                MAX_SPEED * spawnSpeed, 
                spawnSpeed, 
                duration: 0.1f, 
                onValueChange: newVal => goalModifier = newVal,
                ease: Ease.OutCubic)));
    }
    void SlowDown()
    {
        const float MIN_SPEED = 0.2f;
        const float SLOW_DURATION = 2.0f;
        
        if (speed_tween.isAlive) {
            speed_tween.Stop();
        }
        speed_tween = Tween.Custom(
            goalModifier, 
            MIN_SPEED * spawnSpeed, 
            duration: 0.1f, 
            onValueChange: newVal => goalModifier = newVal,
            ease: Ease.InOutSine)
        .Chain(
            Tween.Delay(SLOW_DURATION)
        .Chain(
            Tween.Custom(
                MIN_SPEED, 
                spawnSpeed, 
                duration: 0.2f, 
                onValueChange: newVal => goalModifier = newVal,
                ease: Ease.InOutBack)));
    }

    public void Respawn()
    {
        transform.position = startPosition;
        if (speed_tween.isAlive) {
            speed_tween.Stop();
        }
        speedModifier = 0.0f;
        goalModifier = spawnSpeed;
        moveRight = true;
        transform.localScale = Vector2.one;
    }
    
    bool IsGrounded()
    {
        return touchingMap || touchingWord;
    }

    void Update()
    {
        MoveTowardsGoalSpeed();
        TimeKeeper();
        xPos = transform.position.x;
        currentSpeed = rb.velocity.magnitude;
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

            if (Input.GetKey(KeyCode.Space))
            {
                Jump();
            }
        }

        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(speed, rb.velocity.y);
    }

    private void MoveTowardsGoalSpeed()
    {
        if (IsGrounded()) {
            speedModifier = Mathf.Lerp(speedModifier , goalModifier * (moveRight ? 1.0f : -1.0f), accelStrength * Time.deltaTime);
        }
        

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("collided");
        oldX = transform.position.x;
        if (other.CompareTag("DeathLayer")) {
            OnPlayerDead?.Invoke(this);
            LevelManager.Instance.RestartLevel();
        } else if ((other.CompareTag("BaseLayer") || (other.CompareTag("Word") && !other.isTrigger))){
            testing = true;
            
        }
    }
   
    private void TimeKeeper(){
        if (!testing)
        {
            conditionTimer = 0f;
        }
        else {
            newX = transform.position.x;
         

            if (Mathf.Abs(newX - oldX) < 2f)
            {
                //Debug.Log("oldx: " + oldX + " newx: " + newX);

                conditionTimer += Time.deltaTime;
                //Debug.Log("CurrentTime : " + conditionTimer);
                if (conditionTimer >= .3f)
                {
                    Debug.Log(conditionTimer + " fliped at timer value");
                    FlipDirection();
                    conditionTimer = 0f;
                    testing = false;
                }
            }
            else
            {
                testing = false;
            }
        }

    }

    private void FlipDirection()
    {
        // 
        //Debug.Log("flipping");
        moveRight = !moveRight;
        transform.localScale = new Vector2(transform.localScale.x * -1, 1);
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("BaseLayer")) 
        {
            touchingMap = true;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Jumping"))
            {
                animator.Play("Landing");
            }
        } else if (other.gameObject.CompareTag("Word"))
        {
            touchingWord = true;
        }
    }

    private void OnCollisionExit2D(Collision2D other) {
        if (other.gameObject.CompareTag("BaseLayer")) 
        {
            touchingMap = false;
        } else if (other.gameObject.CompareTag("Word"))
        {
            touchingWord = false;
        }
    }

}