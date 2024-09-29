using UnityEngine;
using TMPro;
using PrimeTween;
using System.Collections.Generic;

public class Word : MonoBehaviour
{
    private TMP_Text textMeshPro; // Reference to the TMP_Text component
    private bool isSolidified = false; // To track if the word has been solidified
    private string currentText = ""; // Text that the player inputs
    private const float destructionDelay = 0.5f;

    public enum WordCategory
    {
        Normal,
        Jump,
        Fast,
        Slow
    }

    // Variable to hold the word's category
    public WordCategory category = WordCategory.Normal;

    public void Awake()
    {
        textMeshPro = GetComponent<TMP_Text>();
    }

    public void Backspace()
    {
        if (currentText.Length > 0)
        {
            currentText = currentText.Substring(0, currentText.Length - 1);
        }
    }

    // Updates the text displayed in the word object
    public void UpdateText(string newText)
    {
        if (!isSolidified)
        {
            currentText = newText;
            RefreshText();
        }
    }

    public void AddCharacter(char c)
    {
        if (!isSolidified) {
            currentText += c;
            RefreshText();
        }
    }

    private void RefreshText()
    {
        textMeshPro.text = currentText;
    }


    // This method checks both the normal word bank and the special categories
    public bool ValidateWord()
    {
        // Access the singleton instance of WordBankLoader
        WordBankLoader wordBankLoader = WordBankLoader.Instance;

        // First, check if the word is in the Normal category (general word bank)
        List<string> normalWords = wordBankLoader.GetWordBank(WordCategory.Normal);
        bool isValidNormalWord = normalWords.Contains(currentText.ToLower());

        if (!isValidNormalWord)
        {
            // Word is invalid in the general category
            return false;
        }

        // If the word is valid in the general category, check if it's in any special categories
        if (IsSpecialWord(out WordCategory specialCategory))
        {
            category = specialCategory; // Update the category if it's a special word
        }

        return true;
    }

    // Check if the word belongs to any special category (Jump, Fast, Slow)
    private bool IsSpecialWord(out WordCategory specialCategory)
    {
        // Access the word bank loader
        WordBankLoader wordBankLoader = WordBankLoader.Instance;

        // Check each special category
        foreach (WordCategory category in new[] { WordCategory.Jump, WordCategory.Fast, WordCategory.Slow })
        {
            List<string> specialWords = wordBankLoader.GetWordBank(category);
            if (specialWords.Contains(currentText.ToLower()))
            {
                specialCategory = category;
                return true;
            }
        }

        // If no special category found, return normal
        specialCategory = WordCategory.Normal;
        return false;
    }

    public void Solidify()
    {
        if (ValidateWord())
        {
            Debug.Log($"{currentText} is a valid word in category {category}!");
        }
        else
        {
            Debug.Log($"{currentText} is not a valid word.");
            DestroyAfterDelay(destructionDelay);
        }

    }
    // Starts a timer to destroy the word object after a delay
    public void DestroyAfterDelay(float delay = destructionDelay)
    {
        Debug.Log("Word destroy called");
        // Creates a Sequence (group of Tweens) that wiggles the word, reduces opacity, and deletes this word once done.
        Sequence.Create()
                .Group(Tween.PositionX(transform, endValue: transform.position.x + 1, duration: delay, cycles: 8, cycleMode: CycleMode.Yoyo))
                .Group(Tween.Alpha(textMeshPro, endValue: 0.0f, ease:Ease.InOutCubic, duration: delay))
                .OnComplete(target: this, target => Destroy(target));
    }   
}
