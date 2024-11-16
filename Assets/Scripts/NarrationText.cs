using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NarrationText : MonoBehaviour
{
    public int currentLevel = 1;
    public TextMeshProUGUI textComponent;
    
    public string[] startLines = {
        "TRAPPED IN A DUNGEON WITH A FIRE BREATHING DRAGON! THE STRANGER IS",
        "Because THE CASTLE BELONGS TO GIANTS! AND THE STRANGER"
    };
    
    public string[] crossedOutLines = {
        "BURNT TO A CRISP!!!",
        "CRUSHED UNDER A CHANDELIER! CUT UP FOR DINNER! SERVED AS FOOD!"
    };

    public string[] endLines = { "WALKS AWAY UNSCRATCHED.", "" };
    public float textSpeed;
    
    private int index;

    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
        Debug.Log("is debug even working");
    }

    void OnEnable()
    {
        LevelManager.OnLevelRestart += HandleLevelRestart;
    }

    void HandleLevelRestart(LevelManager levelManager)
    {
        Debug.Log("Textbox restart.");
        ResetText();
        StartDialogue();
        currentLevel = levelManager.GetSceneIndex();
        SmugText();
    }

    void SmugText(){
        Debug.Log("Smugtext called");
    }


    void StartDialogue()
    {
        index = 0;
        if (index < startLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            Debug.LogWarning("Index out of bounds for startLines.");
        }
    }

    IEnumerator TypeLine()
    {
        foreach (char c in startLines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

        void ResetText()
    {
        textComponent.text = string.Empty;
        index = 0;
    }
}