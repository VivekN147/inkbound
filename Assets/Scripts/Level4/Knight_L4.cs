using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knight_L4 : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 25f; // Speed of movement
    private float speedModifier = 1.0f;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        // Apply velocity to the Rigidbody2D based on the input and speed
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(-baseSpeed * speedModifier * LevelManager.Instance.gameRunSpeed, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PassLayer")) {
            Destroy(gameObject);
        }
    }
    
    
}
