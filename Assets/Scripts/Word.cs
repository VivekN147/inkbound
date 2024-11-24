using UnityEngine;
using TMPro;
using PrimeTween;
using System.Collections.Generic;
//using System.Text.RegularExpressions;
using System;
<<<<<<< HEAD
//using log4net.Core;
//using UnityEditor.UI;
//using PlasticPipe.PlasticProtocol.Messages;
=======
// using log4net.Core;
// using UnityEditor.UI;
// using PlasticPipe.PlasticProtocol.Messages;
>>>>>>> main

public class Word : MonoBehaviour
{
    private TMP_Text textMeshPro; // Reference to the TMP_Text component
    private BoxCollider2D hitbox;
    private bool isSolidified = false; // To track if the word has been solidified
    private string currentText = ""; // Text that the player inputs
    private const float destructionDelay = 0.5f;
    private const int TILE_SIZE = 8;
    private Player player;
    public bool dissolving = false;

    // Each special word can be collided with once
    private int collisionsLeft = 1; 
    public enum WordCategory
    {
        Normal,
        Jump,
        Fast,
        Slow
    }

    private Sequence dissolve_tween;

    // Variable to hold the word's category
    public WordCategory category = WordCategory.Normal;
    public static event Action<WordCategory> OnWordCollide;
    public static event Action OnSolidify;



    public void Awake()
    {
        textMeshPro = GetComponent<TMP_Text>();
        hitbox = GetComponent<BoxCollider2D>();
        player = Player.Instance;
        Refresh();
    }
    
    void OnEnable(){
        LevelManager.OnLevelRestart += DissolveEvent;
        
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= DissolveEvent;
    }

    public void Backspace()
    {
        if (currentText.Length > 0)
        {
            currentText = currentText.Substring(0, currentText.Length - 1);
            Refresh();
        }
    }

    // Updates the text displayed in the word object
    public void UpdateText(string newText)
    {
        if (!isSolidified)
        {
            currentText = newText;
            Refresh();
        }
    }

    public void AddCharacter(char c)
    {
        if (!isSolidified) {
            currentText += c;
            Refresh();
        }
    }

    private void Refresh()
    {
        RefreshText();
        ResizeHitbox(currentText);
    }
    private void RefreshText()
    {
        textMeshPro.text = currentText;
        ResizeHitbox(currentText);
    }


    private void ResizeHitbox(string text) 
    {
        // make sure width is never 0
        float w = text.Length > 0 ? text.Length * TILE_SIZE : 0.1f;
        const int h = TILE_SIZE;
        float x = w / 2;
        const int y = -TILE_SIZE / 2;
        // 8 * letters wide, 8 tall
        hitbox.size = new Vector2(w, h);
        // Position center at half of size so that left edge stays stationary 
        hitbox.offset = new Vector2(x, y);
    }

    public int GetLength() {
        return currentText.Length;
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



    public bool Solidify()
    {
        if (ValidateWord())
        {
            Debug.Log($"{currentText} is a valid word in category {category}!");
            hitbox.isTrigger = false;
            AddCharacter(' ');
            ResizeHitbox(currentText);
            OnSolidify?.Invoke();
            hitbox.enabled = false;
            hitbox.enabled = true;
            return true;
        }
        else
        {
            Dissolve();
            return false;
        }

    }

    public void DissolveEvent(LevelManager levelManager)
    {
        if (gameObject != null)
        {
            dissolving = true;

            DestroyAfterDelay(destructionDelay);
        }
    }
    public void Dissolve()
    {
        dissolving = true;

        Debug.Log($"{currentText} is not a valid word.");
        DestroyAfterDelay(destructionDelay);
    }

    // Starts a timer to destroy the word object after a delay
    public void DestroyAfterDelay(float delay = destructionDelay)
    {
        // Creates a Sequence (group of Tweens) that wiggles the word, reduces opacity, and deletes this word once done.
        if (dissolve_tween.isAlive) {
            dissolve_tween.Stop();
        }
        dissolve_tween = Sequence.Create()
                .Group(Tween.PositionX(transform, endValue: transform.position.x + 1, duration: delay / 8f, cycles: 8, cycleMode: CycleMode.Yoyo))
                .Group(Tween.Alpha(textMeshPro, endValue: 0.0f, ease:Ease.InOutCubic, duration: delay))
                .OnComplete(target: gameObject, target => Destroy(target));
    }

    void CollideWithPlayer(bool isTrigger)
    {
        if (!dissolving) {
            if (isTrigger && hitbox.isTrigger) // player's trigger entered word
            {
                Solidify();
            } else if (!hitbox.isTrigger) 
            { // player's hitbox entered word's
                // only do special effect if word is solid and collisions left
                if (collisionsLeft > 0) {
                    collisionsLeft--;
                    OnWordCollide?.Invoke(category);
                } 
            }
        }

    }

    /// <summary>
    /// Sent when an incoming collider makes contact with this object's
    /// collider (2D physics only).
    /// </summary>
    /// <param name="other">The Collision2D data associated with this collision.</param>
    void OnCollisionEnter2D(Collision2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            CollideWithPlayer(false);
        }
    }

    /// <summary>
    /// Sent when another object enters a trigger collider attached to this
    /// object (2D physics only).
    /// </summary>
    /// <param name="other">The other Collider2D involved in this collision.</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && other.isTrigger)
        {
            CollideWithPlayer(true); 
        }
    }
}
