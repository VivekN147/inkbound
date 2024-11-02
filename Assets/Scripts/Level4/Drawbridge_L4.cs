using System.Collections;
using System.Collections.Generic;
using Codice.CM.Triggers;
using UnityEngine;

public class Drawbridge_L4 : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D rb;
    void Start()
    {
        // Apply velocity to the Rigidbody2D based on the input and speed
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(0, 10);
    }
}
