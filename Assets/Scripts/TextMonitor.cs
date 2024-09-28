using UnityEngine;
using UnityEngine.Tilemaps;

public class TextMonitor : MonoBehaviour
{
    public Tilemap tilemap; // Reference to the Tilemap
    public GameObject textPrefab; // Prefab with a TextMesh or TextMeshPro component to display text
    //public Font textFont; // The font used for the text
    public int fontSize = 8; // Font size (8x8 pixels)
    
    private GameObject currentTextObject;
    private string currentText = "";
    
    void Update()
    {
        // Check for mouse click
        if (Input.GetMouseButtonDown(0))
        {
            SelectTile();
        }
        
        // Check if a tile is selected and listen for input
        if (currentTextObject != null)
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

        // Spawn a text object at the tile's center
        if (currentTextObject != null)
        {
            Destroy(currentTextObject); // Remove the previous text object
        }

        currentTextObject = Instantiate(textPrefab, tileCenter, Quaternion.identity);
        TextMesh textMesh = currentTextObject.GetComponent<TextMesh>();
        //textMesh.font = textFont;
        textMesh.fontSize = fontSize;
        currentText = ""; // Clear current text
        UpdateTextDisplay();
    }

    void ListenForInput()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // Handle backspace
            {
                if (currentText.Length > 0)
                {
                    currentText = currentText.Substring(0, currentText.Length - 1);
                }
            }
            else if (c == '\n' || c == '\r') // Handle enter (if needed)
            {
                // Finalize input if needed, e.g., confirm or close text input
            }
            else
            {
                // Add character to the current text
                currentText += c;
            }
            UpdateTextDisplay();
        }
    }

    void UpdateTextDisplay()
    {
        if (currentTextObject != null)
        {
            TextMesh textMesh = currentTextObject.GetComponent<TextMesh>();
            textMesh.text = currentText;
        }
    }
}