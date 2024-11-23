using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndLineTrigger : MonoBehaviour
{
    public GameObject textbox;
    private NarrationText narrationText;
        void Start()
    {
        narrationText = textbox.GetComponent<NarrationText>();
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(narrationText);
            narrationText.AddEndLine();
        }
    }
}
