using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmugLineTrigger : MonoBehaviour
{
    public GameObject textbox;
    private NarrationText narrationText;
    private bool triggered = false;
    void Start()
    {
        narrationText = textbox.GetComponent<NarrationText>();
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered) {
            triggered = true;
            if (other.CompareTag("Player"))
            {
                Debug.Log(narrationText);
                narrationText.SmudgeLineText();
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            triggered = false;
        }
    }
}