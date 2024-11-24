/*using System.Collections;
using System.Collections.Generic;
<<<<<<< HEAD
using Codice.CM.Triggers;*/
=======
// using Codice.CM.Triggers;
>>>>>>> main
using UnityEngine;

public class Drawbridge_L4 : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D rb;
    private Vector2 startPosition;
    private bool startRising = false;
    void Start()
    {
        // Apply velocity to the Rigidbody2D based on the input and speed
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }
    void OnEnable(){
        LevelManager.OnLevelRestart += ResetEvent;
        
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= ResetEvent;
    }

    public void ResetEvent(LevelManager levelManager)
    {
        startRising = false;
        transform.position = startPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.Instance.transform.position.x > 180)
        {
            startRising = true;
        }
        if (startRising)
        {
            rb.velocity = new Vector2(0, 10 * LevelManager.Instance.gameRunSpeed);
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }
}
