using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NarrationText : MonoBehaviour
{

    [SerializeField] public int currentLevel; //Reminder to subtract 1 from it b/c we are 0 indexed
    public TextMeshProUGUI textComponent;
    private bool endLineFlag = false;
    private bool smudgeLineFlag = false;
    
    public string[] startLines = {
        "TRAPPED IN A DUNGEON WITH A FIRE BREATHING DRAGON! THE STRANGER",
        "Because THE CASTLE BELONGS TO GIANTS! AND THE STRANGER",
        "LEVEL 3 START LINE",
        "WHICH IS A GATE HOUSE WITH KNIGHTS AT THE READY! AND THE STRANGER"
    };
    
    public string[] smugLines = {
        "IS BURNT TO A CRISP!!!",
        "CRUSHED UNDER A CHANDELIER! CUT UP FOR DINNER! SERVED AS FOOD!",
        "LEVEL 3 SMUDGE LINE",
        "IS RECAPTURED"
    };

    public string[] endLines =
    {
        " WALKS AWAY UNSCRATCHED.", 
        "leaps away without losing a limb",
        "LEVEL 3 END LINE",
        "DODGES THEIR ATTACKS"
    };
    public string[] deathLines = { "IN THE RED FLAMES" };
    public float textSpeed;

    void Start()
    {
        textComponent.text = string.Empty;
        // currentLevel = 0;
        endLineFlag = false;
        StartDialogue();
    }

    void OnEnable()
    {
        LevelManager.OnLevelRestart += HandleLevelRestart;
    }

    void HandleLevelRestart(LevelManager levelManager)
    {
        ResetText();
        // currentLevel = levelManager.GetSceneIndex() - 1;
        // Debug.Log("This level is: " + currentLevel);

        StartDialogue();
    }


    void StartDialogue()
    {
        if (currentLevel < startLines.Length && currentLevel < smugLines.Length)
        {
            string combinedContent = startLines[currentLevel] + " " + smugLines[currentLevel];
            textComponent.text = combinedContent;
            // StartCoroutine(TypeLine(combinedContent));
        }
        else
        {
            Debug.LogWarning("Index out of bounds for startLines or smugLines.");
        }
    }

    IEnumerator TypeLine(string content)
    {
        // textComponent.text = "";
        foreach (char c in content)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        yield return new WaitForSeconds(0.6f);
        // StartCoroutine(AddStrikethroughToSmugLine());
    }

    IEnumerator AddStrikethroughToSmugLine()
    {
        string startContent = startLines[currentLevel];
        string smugContent = smugLines[currentLevel];

        textComponent.text = startContent + " " + smugContent;

        // Gradually apply strikethrough to smugContent character by character
        for (int i = 1; i <= smugContent.Length; i++)
        {
            string strokedPart = $"<s>{smugContent.Substring(0, i)}</s>";
            string remainingPart = smugContent.Substring(i);
            textComponent.text = startContent + " " + strokedPart + remainingPart;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    IEnumerator TypeEndLineText(){
        string content  = endLines[currentLevel];
        textComponent.text = startLines[currentLevel];

        foreach (char c in content)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    public void SmudgeLineText()
    {
        StartCoroutine(AddStrikethroughToSmugLine());
    }

    public void AddDeathLine()
    {
        string content = deathLines[currentLevel];
        StartCoroutine(TypeLine(content));
    }

   public void AddEndLine(){
        if(!endLineFlag){
            StartCoroutine(TypeEndLineText());
            endLineFlag = true;
        }
    }
   
   


    void ResetText()
    {
        textComponent.text = string.Empty;
}
}