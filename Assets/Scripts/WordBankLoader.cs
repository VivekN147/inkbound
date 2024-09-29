using System.Collections.Generic;
using UnityEngine;

public class WordBankLoader : MonoBehaviour
{
    public static WordBankLoader Instance { get; private set; } // Singleton instance

    [System.Serializable]
    public class WordBank
    {
        public List<string> Jump;
        public List<string> Fast;
        public List<string> Slow;
        public List<string> Normal;
    }

    public TextAsset wordBankJsonFile; // Drag the JSON file here in the Inspector
    private Dictionary<Word.WordCategory, List<string>> wordBanks = new Dictionary<Word.WordCategory, List<string>>();

    private void Awake()
    {
        // Ensure that only one instance exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes if necessary
            LoadWordBanks();
        }
        else
        {
            Destroy(gameObject); // Destroy duplicates
        }
    }

    public void LoadWordBanks()
    {
        if (wordBankJsonFile != null)
        {
            WordBank wordBank = JsonUtility.FromJson<WordBank>(wordBankJsonFile.text);
            
            // Map WordCategory enum to each list in the WordBank
            wordBanks[Word.WordCategory.Jump] = wordBank.Jump;
            wordBanks[Word.WordCategory.Fast] = wordBank.Fast;
            wordBanks[Word.WordCategory.Slow] = wordBank.Slow;
            wordBanks[Word.WordCategory.Normal] = wordBank.Normal;
        }
        else
        {
            Debug.LogError("Word bank JSON file not assigned.");
        }
    }

    public List<string> GetWordBank(Word.WordCategory category)
    {
        if (wordBanks.ContainsKey(category))
        {
            return wordBanks[category];
        }
        else
        {
            return new List<string>(); // Return an empty list if category not found
        }
    }
}
