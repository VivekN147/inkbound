using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using PrimeTween;

public class NarrationText : MonoBehaviour
{

    public static NarrationText Instance { get; private set; }
    public bool openingCutscene = false;
    [SerializeField] public int currentLevel;
    public TextMeshProUGUI textComponent;
    private bool endLineFlag = false;
    private bool smudgeLineFlag = false;
    public bool level2;
    
    private string[] startLines = {
        "level 0",
        "TRAPPED IN A DUNGEON WITH A FIRE BREATHING DRAGON! THE STRANGER",
        "Because THE CASTLE BELONGS TO GIANTS! AND THE STRANGER ",
        "THE STRANGER ENTERS A HALLWAY ABOVE THE ARMOR AND",
        "WHICH IS A GATE HOUSE WITH KNIGHTS AT THE READY! AND THE STRANGER",
        "BUT THE DRAWBRIDGE IS BROKEN! THERE IS NOWHERE TO RUN. THE STRANGER TAKES A LEAP OF FAITH AND",
        "ACROSS THE SHORE IS A GARDEN OF TREACHERY."
    };
    
    private string[] smugLines = {
        "level 0",
        "IS BURNT TO A CRISP!!!",
        "IS CRUSHED UNDER A CHANDELIER!",
        "GETS TRAMPLED BY KNIGHTS",
        "IS RECAPTURED!",
        "DROWNS",
        "VICIOUS OVERGROWN PLANTS ENTRAP THE STRANGER."
    };

    private string[] endLines = { 
        " level 0",
        " WALKS AWAY UNSCRATCHED.",
        " LEAPS AWAY WITHOUT LOSING A LIMB.",
        " CROSSES INTO THE NEXT ROOM.",
        " DODGES THEIR ATTACKS.",
        " LANDS ON THE OPPOSITE SHORE.",
        " YET, THE STRANGER ESCAPES TO LIVE ANOTHER DAY..."
    };

    private string[] deathLines = { "IN THE RED FLAMES" };

    private string[] level2Lines = {"IS CRUSHED UNDER A CHANDELIER!", "IS CUT UP FOR DINNER!", "IS SERVED AS FOOD!"};

    private int start = 1;
    private int end;

    private int counter = 0;
    public float textSpeed;

    public float fadeInDuration;
    private GameObject[] textElements;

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

    void Start()
    {
        if (openingCutscene) return;
        if (level2) {
            end = level2Lines[0].Length;
        } else {
            end = smugLines[currentLevel].Length;
        }
        textComponent.text = string.Empty;
        // currentLevel = 0;
        endLineFlag = false;
        StartDialogue();

        this.FadeText(0, 1);
    }

    void OnEnable()
    {
        LevelManager.OnLevelRestart += HandleLevelRestart;
    }

    void HandleLevelRestart(LevelManager levelManager)
    {
        counter = 0;
        ResetText();
        // currentLevel = levelManager.GetSceneIndex() - 1;
        // Debug.Log("This level is: " + currentLevel);

        StartDialogue();
    }


    void StartDialogue()
    {
        if (currentLevel < startLines.Length && currentLevel < smugLines.Length)
        {
            if (!level2) {
                string combinedContent = startLines[currentLevel] + " " + smugLines[currentLevel];
                textComponent.text = combinedContent;
                // StartCoroutine(TypeLine(combinedContent));
            } else {
                string combinedContent = startLines[currentLevel] + " " + level2Lines[0];
                textComponent.text = combinedContent;
                // StartCoroutine(TypeLine(combinedContent));
            }
            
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

        if (level2) {
            smugContent = level2Lines[counter];
        }

        textComponent.text = startContent + " " + smugContent;
        Debug.Log(smugContent + " smugContent");
        Debug.Log(textComponent.text);

        // Gradually apply strikethrough to smugContent character by character
        for (int i = 1; i <= smugContent.Length; i++)
        {
            string strokedPart = $"<s>{smugContent.Substring(0, i)}</s>";
            string remainingPart = smugContent.Substring(i);
            textComponent.text = startContent + " " + strokedPart + remainingPart;
            yield return new WaitForSeconds(textSpeed);
        }
        Debug.Log("reached end of corountine " + counter);
        counter += 1;

        if (level2 && counter < level2Lines.Length) {
            textComponent.text = startContent;
            StartCoroutine(TypeLine(" " + level2Lines[counter]));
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



    public void FadeText(float start, float end)
    {
        if(textElements == null)
        {
            textElements = GameObject.FindGameObjectsWithTag("NarrationText");
        }

        // Use Tween to fade-in the text
        foreach (GameObject textGameObj in textElements)
        {
            TMP_Text textElement = textGameObj.GetComponent<TMP_Text>();

            Tween.Custom(start, end, duration: fadeInDuration, onValueChange: newVal =>
            {
                textElement.alpha = newVal;
            });
        }
    }
}