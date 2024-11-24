using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TMPro;
using PrimeTween;

public class OpeningCutscene : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public float slowTextSpeed = 0.4f;
    public float fastTextSpeed = 0.01f;

public static OpeningCutscene Instance { get; private set; }
        private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void ClearLine() {
        textComponent.text = "";
    }
    IEnumerator TypeLineCR(string content, bool useSlowSpeed = false)
    {
        foreach (char c in content)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(
                useSlowSpeed ? slowTextSpeed : fastTextSpeed);
        }
    }

    void TypeLine(string content, bool useSlowSpeed = false)
    {
        StartCoroutine(TypeLineCR(content, useSlowSpeed));
    }

    // Start is called before the first frame update
    void Start()
    {
        ClearLine();
        DoCutscene();
    }

    void DoCutscene() 
    {
        // Halt the player just outside of screen
        Player.Instance.animating = true;
        Player.Instance.SetStopped(true);
        // Tell player to come in 
        var curDelay = 1.0f;
        Tween.Delay(curDelay, onComplete: () => {
            TypeLine("After receiving a quest from a mysterious stranger, the hero enters.");
        });
        curDelay += 5.0f;
        Tween.Delay(curDelay, onComplete: () => {
            TypeLine("...", true);
        });
        curDelay += 1.5f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("The hero enters.");
        curDelay += 10f;
        });
        Tween.Delay(curDelay, onComplete: () => {
            Player.Instance.SetStopped(false);
        });
        curDelay += 1.5f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("You!");
            Player.Instance.SetStopped(true);
        });
        curDelay += 1.5f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("You're not supposed to be here! You were supposed to give the quest and walk away. What did you do to the hero?");
            Player.Instance.SetStopped(false);
        });
        curDelay += 5.5f;
        Tween.Delay(curDelay, onComplete: () => {
            Player.Instance.SetStopped(true);
        });
        curDelay += 1.0f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("...", true);
        });
        curDelay += 1.6f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("You want to be the hero?");
        });
        curDelay += 2.4f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("...", true);
        });
        curDelay += 1.8f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("Well. ");
        });
        curDelay += 0.5f;
        Tween.Delay(curDelay, onComplete: () => {
            Player.Instance.SetStopped(false);
            Player.Instance.baseSpeed = 35.0f;
        });
        curDelay += 0.7f;
        Tween.Delay(curDelay, onComplete: () => {
            ClearLine();
            TypeLine("Why don't we see you try to survive when you're...");
        });
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
