using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Tilemaps;

public class WordMonitor : MonoBehaviour
{
    private Tilemap tilemap; // Reference to the Tilemap
    public string wordPrefabAddress; // Prefab with a Word component (TMP_Text attached)
    private GameObject wordPrefab;
    private Word currentWord; // Stores the currently active word being typed

    private void Awake()
    {
        // Find the BaseLayer Tilemap
        GameObject baseLayerObject = GameObject.FindGameObjectWithTag("BaseLayer");
        if (baseLayerObject != null)
        {
            tilemap = baseLayerObject.GetComponent<Tilemap>();
        }
        else
        {
            Debug.LogError("BaseLayer Tilemap not found!");
        }
        LoadAddressable();
    }

    void LoadAddressable()
    {
        Addressables.LoadAssetAsync<GameObject>(wordPrefabAddress).Completed += OnAssetLoaded;
    }

    private void OnAssetLoaded(AsyncOperationHandle<GameObject> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            wordPrefab = handle.Result;
        }
        else
        {
            Debug.LogError("Failed to load wordPrefab.");
        }
    }


    void Update()
    {
        // Check for mouse click
        if (Input.GetMouseButtonDown(0))
        {
            SelectTile();
        }

        // Check if a word object is active and listen for input
        if (currentWord != null)
        {
            ListenForInput();
        }
    }

    void SelectTile()
    {
        // Convert mouse position to world position
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0; // Ensure z is 0 since it's a 2D game

        // Convert world position to tile position
        Vector3Int tilePosition = tilemap.WorldToCell(worldPos);

        // Get the center of the selected tile
        Vector3 tileCenter = tilemap.GetCellCenterWorld(tilePosition);

        // Spawn a new Word object at the tile's center
        if (currentWord != null)
        {
            // Start the destruction timer to remove the previous word after 0.5 seconds
            currentWord.DestroyAfterDelay();
        }

        // Instantiate the prefab and assign it as the new current word
        GameObject newTextObject = Instantiate(wordPrefab, tileCenter, Quaternion.identity);
        currentWord = newTextObject.GetComponent<Word>();
        currentWord.UpdateText("");
    }

    void ListenForInput()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // Handle backspace
            {
                currentWord.Backspace();
            }
            else if (c == '\n' || c == '\r' || c == ' ') // Handle enter or space
            {
                currentWord.Solidify(); // Finalize the word input
                currentWord = null;
            }
            else
            {
                // Add character to the current text
                currentWord.AddCharacter(c);
            }
        }
    }

}
