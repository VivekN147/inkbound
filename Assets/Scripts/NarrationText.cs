using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NarrationText : MonoBehaviour
{
    public int currentLevel = 0;
    public TextMeshProUGUI textComponent;
    private bool endLineFlag = false;
    
    public string[] startLines = {
        "TRAPPED IN A DUNGEON WITH A FIRE BREATHING DRAGON! THE STRANGER IS",
        "Because THE CASTLE BELONGS TO GIANTS! AND THE STRANGER"
    };
    
    public string[] smugLines = {
        "BURNT TO A CRISP!!!",
        "CRUSHED UNDER A CHANDELIER! CUT UP FOR DINNER! SERVED AS FOOD!"
    };

    public string[] endLines = { " WALKS AWAY UNSCRATCHED.", "ENDLINE NO.2" };
    public float textSpeed;

    void Start()
    {
        textComponent.text = string.Empty;
        currentLevel = 0;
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
        currentLevel = levelManager.GetSceneIndex() - 1;

        StartDialogue();
    }


    void StartDialogue()
    {
        if (currentLevel < startLines.Length && currentLevel < smugLines.Length)
        {
            string combinedContent = startLines[currentLevel] + " " + smugLines[currentLevel];
            StartCoroutine(TypeLine(combinedContent));
        }
        else
        {
            Debug.LogWarning("Index out of bounds for startLines or smugLines.");
        }
    }

    IEnumerator TypeLine(string content)
    {
        textComponent.text = "";
        foreach (char c in content)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        yield return new WaitForSeconds(0.6f);
        StartCoroutine(AddStrikethroughToSmugLine());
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

        foreach (char c in content)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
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