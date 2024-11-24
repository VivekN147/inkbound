using System;
/*using System.Collections;
using System.Collections.Generic;*/
using UnityEngine;
using PrimeTween;
<<<<<<< HEAD
//using Unity.VisualScripting.YamlDotNet.Core.Tokens;
//using UnityEngine.SceneManagement;
=======
// using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine.SceneManagement;
>>>>>>> main

public class Player : MonoBehaviour
{
    [SerializeField] public float baseSpeed = 25f; // Speed of movement
    [SerializeField] private float jumpVelocity = 60f;
    [SerializeField] private float accelStrength = 5.0f;
    [SerializeField] private float jumpBoost = 0.3f;
    [SerializeField] private bool manualControl = true;
    [SerializeField] private bool canReloadScene = true;
    [SerializeField] private KeyCode reloadSceneButton = KeyCode.BackQuote;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private bool moveRight = true;
    public bool animating = false;
    public bool stopped = false;

    public bool isMoving;
    private bool touchingMap = false;
    private Word.WordCategory currentCategory = Word.WordCategory.Normal;
    private bool touchingWord = false;
    private GameObject touchingWordObject;
    [SerializeField] private float currentSpeed;

    [SerializeField]
    private float spawnSpeed = 1.0f;
    private float speedModifier = 1.0f;
    private float goalModifier = 1.0f;
    private float yVelocity;
    private bool testing = false;



    private Vector2 startPosition;
    private float conditionTimer = 0f;
    private float oldX;
    private float newX;
    [SerializeField] private float xPos;

    private float yBoost = 0.0f;
    private Rigidbody2D rb;
    private BoxCollider2D[] allColliders;
    private Sequence speed_tween;

    public static Player Instance { get; private set; }
    public static event Action<Player> OnPlayerDead;

    private float lastYVel = 0;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        // Ensure that only one instance exists
        /*LevelManager levMan = FindObjectOfType<LevelManager>();
        int curLev = levMan.sceneIndex;
        if (curLev == 6) //checking if we're on level 6, curLev == 6 or curLev == 5?
        {
            baseSpeed = 40f;
        }
        else{
            baseSpeed = 25f;
        }*/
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
        allColliders = this.GetComponents<BoxCollider2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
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
        if (category != Word.WordCategory.Normal)
        {
            Debug.Log("Player collided with category " + category);
        }
        switch (category)
        {
            case Word.WordCategory.Jump:
                yBoost = (lastYVel < 0) ? -lastYVel : 0;
                Debug.Log(yBoost);
                float delay = yBoost > 60 ? 0 : 0.4f;
                Invoke(nameof(ConditionalJump), delay);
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

    void ConditionalJump()
    {

        if (currentCategory == Word.WordCategory.Jump && IsGrounded())
        {
            Jump();
        }
        else
        {
            Debug.Log(currentCategory);
            Debug.Log(IsGrounded());
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpVelocity + jumpBoost * yBoost);
        animator.Play("Jumping");
    }
    void SpeedUp()
    {
        const float MAX_SPEED = 2.0f;
        const float SPEED_DURATION = 1.5f;

        if (speed_tween.isAlive)
        {
            speed_tween.Stop();
        }

        speed_tween = Tween.Custom(
            goalModifier,
            MAX_SPEED * spawnSpeed,
            duration: 0.1f,
            onValueChange: newVal => { goalModifier = newVal; },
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

        if (speed_tween.isAlive)
        {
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
        if (speed_tween.isAlive)
        {
            speed_tween.Stop();
        }
        speedModifier = 0.0f;
        rb.velocity = Vector2.zero;
        goalModifier = spawnSpeed;
        moveRight = true;
        transform.localScale = Vector2.one;

        // Enable Collider when respawned
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        allColliders[0].enabled = true;
        allColliders[1].enabled = true;

        animator.Play("Walking");
        SetAlpha(1.0f);
    }

    bool IsGrounded()
    {
        return touchingMap || touchingWord;
    }

    void Update()
    {
        lastYVel = rb.velocity.y;
        MoveTowardsGoalSpeed();
        //TimeKeeper();
        xPos = transform.position.x;
        currentSpeed = rb.velocity.magnitude;
        // if (canReloadScene && Input.GetKeyDown(reloadSceneButton))
        // {
        //     ReloadCurrentScene();
        // }

        if (manualControl)
        {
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

        baseSpeed = LevelManager.Instance.IsLevelCompleted() ? 0 : baseSpeed;
        var speed = baseSpeed * speedModifier * LevelManager.Instance.gameRunSpeed;
        isMoving = speed > 0;
        if (LevelManager.Instance.gameRunSpeed > 0)
        {
            yVelocity = rb.velocity.y;
        }

        // Apply velocity to the Rigidbody2D based on the input and speed
        rb.velocity = new Vector2(moveRight ? speed : -speed, LevelManager.Instance.gameRunSpeed > 0 ? yVelocity : 0);
    }

    private void MoveTowardsGoalSpeed()
    {
        if (IsGrounded())
        {
            if (animating && stopped) {
                speedModifier = Mathf.Lerp(speedModifier, 0, accelStrength * Time.deltaTime);
            } else {
                speedModifier = Mathf.Lerp(speedModifier, goalModifier * (moveRight ? 1.0f : -1.0f), accelStrength * Time.deltaTime);

            }
        }


    }

    public void SetStopped(bool on) {
        stopped = on;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        oldX = transform.position.x;
        if (other.CompareTag("DeathLayer"))
        {
            Die();
        }
        else if ((other.CompareTag("BaseLayer") || (other.CompareTag("Word") && !other.isTrigger)))
        {
            testing = true;

        }
    }

    private void SetAlpha(float alpha)
    {
        // Get the current color of the sprite
        Color color = spriteRenderer.color;

        // Set the alpha to 0.5 (50% opacity)
        color.a = alpha;

        // Apply the new color back to the sprite
        spriteRenderer.color = color;
    }

    public void Die()
    {
        // Deactivate Collider
        allColliders[0].enabled = false;
        allColliders[1].enabled = false;

        // Play death anim and freeze player
        //OnPlayerDead?.Invoke(this);
        animator.Play("Death");
        rb.constraints = RigidbodyConstraints2D.FreezePosition;

        Tween.Custom(1.0f, 0.0f, duration: 0.75f, onValueChange: newVal => {
            SetAlpha(newVal);
            },
            ease: Ease.InSine,
            startDelay: 0.1f
        );
        Tween.Delay(1.0f).OnComplete(() => 
        {
            OnPlayerDead?.Invoke(this);
            LevelManager.Instance.RestartLevel();
        });
    }
    private void TimeKeeper()
    {
        if (!testing)
        {
            conditionTimer = 0f;
        }
        else
        {
            newX = transform.position.x;


            if (Mathf.Abs(newX - oldX) < 0.6f)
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

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("BaseLayer"))
        {
            touchingMap = true;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Jumping"))
            {
                animator.Play("Landing");
            }
        }
        else if (other.gameObject.CompareTag("Word"))
        {
            touchingWord = true;
            touchingWordObject = other.gameObject;
            currentCategory = other.gameObject.GetComponent<Word>().category;
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Jumping"))
            {
                animator.Play("Landing");
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("BaseLayer"))
        {
            touchingMap = false;
        }
        else if (other.gameObject.CompareTag("Word"))
        {
            if (touchingWordObject == other.gameObject)
            {
                touchingWord = false;
            }
        }
    }

}
