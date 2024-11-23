using PrimeTween;
using UnityEngine;

public class KnightMarch : MonoBehaviour
{
    private const float MAX_SPEED = 12f;
    public float cooldown = 4.0f; // change this to track global time so all knights stab in sync
    public float stabTime = 1.0f;
    [SerializeField] GameObject spearHitbox;
    [SerializeField] Animator animator;
    private float curr_speed = MAX_SPEED;
    private bool stabbing;
    private float spearOffset = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        float screenWidth = 360;
        // if we are beyond the camera screen to the left, destroy object
        if (Player.Instance.transform.position.x - screenWidth / 2 > transform.position.x)
        {
            Destroy(gameObject);
        }

        if (TimerManager.Instance.GetTimeElapsed() % cooldown <= stabTime)
        {
            curr_speed = 0;
            StabSpear();
        }
        else
        {
            stabbing = false;
            animator.Play("knight_l3_walk");
            curr_speed = MAX_SPEED;
        }
        spearHitbox.transform.position = new Vector2(transform.position.x, transform.position.y + spearOffset);
        transform.Translate(curr_speed * Time.deltaTime * Vector2.left);
    }

    void OnEnable()
    {
        LevelManager.OnLevelRestart += DestroyEvent;
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= DestroyEvent;
    }

    void StabSpear()
    {
        if (stabbing == false)
        {
            stabbing = true;
            animator.speed = 0;
            Tween.Delay(duration: 0.33f, () =>
            {
                animator.speed = 1;
                animator.Play("knight_l3_jab");
                spearOffset = 8;
                    Tween.Delay(duration: 0.16f, () => spearOffset = 0);
            });
        }
    }

    void DestroyEvent(LevelManager levelManager)
    {
        Destroy(gameObject);
    }
}