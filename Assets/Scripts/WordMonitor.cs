using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Tilemaps;
using System.Text.RegularExpressions;
using System.Threading;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using PrimeTween;

public class WordMonitor : MonoBehaviour
{
    private Tilemap tilemap; // Reference to the Tilemap
    public string wordPrefabAddress; 
    public string typableSpriteName = "tileset_0";
    public string untypableSpriteName = "tileset_1";
    public Vector3Int initialCursorPos;
    private Vector3 tileSizeOffset = new Vector3(-4, 4, 0);

    private GameObject typingCursor;
    private GameObject wordPrefab;
    private Word currentWord; // Stores the currently active word being typed
    private Tile currentTile;
    private Vector3Int currentTilePos;
    private bool currentTileTypable = true;
    private HashSet<Vector3Int> filledTiles = new HashSet<Vector3Int>();
    private List<Vector3Int> typableTilePositions = new List<Vector3Int>();
    private TileBase typableTile;
    private TileBase untypableTile;
    private Vector3 tileCenter;
    private bool wordStarted = false;
    private int halfway = 0;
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
        // Check if the GameObject has any children
        if (transform.childCount > 0)
        {
            // Get the first child (index 0)
            Transform firstChild = transform.GetChild(0);
            typingCursor = firstChild.gameObject;
        }
        else
        {
            Debug.Log("This GameObject has no children.");
        }
        typableTile = FindTileBySpriteName(typableSpriteName);
        FindTypableTiles();
        untypableTile = FindTileBySpriteName(untypableSpriteName);
        currentTilePos = initialCursorPos;
        Debug.Log(currentTilePos);
        SelectTile();
    }
    
    void OnEnable(){
        LevelManager.OnLevelRestart += ResetAllTiles;
        Player.OnPlayerDead += ResetCursor;
        Word.OnSolidify += OnCurrentWordSolidified;
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= ResetAllTiles;
        Player.OnPlayerDead -= ResetCursor;
        Word.OnSolidify -= OnCurrentWordSolidified;
    }

    void FindTypableTiles()
    {
        BoundsInt bounds = tilemap.cellBounds;

        // Loop through all cells in the tilemap's bounds
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(position);

                // Check if the tile exists
                if (tile == typableTile)
                {
                    typableTilePositions.Add(position);
                }
            }
        }
    }
    void ResetAllTiles(LevelManager levelManager)
    {
        foreach (Vector3Int typableTilePos in typableTilePositions)
        {
            tilemap.SetTile(typableTilePos, typableTile);
        }
    }
    void LoadAddressable()
    {
        Addressables.LoadAssetAsync<GameObject>(wordPrefabAddress).Completed += OnAssetLoaded;
    }

    private TileBase FindTileBySpriteName(string spriteName)
    {
        // Get the bounds of the Tilemap
        BoundsInt bounds = tilemap.cellBounds;

        // Loop through all cells in the tilemap's bounds
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(position);

                // Check if the tile exists
                if (tile != null)
                {
                    // Cast to Tile to access the sprite
                    Tile tileWithSprite = tile as Tile;

                    if (tileWithSprite != null && tileWithSprite.sprite != null)
                    {
                        // Check if the sprite name matches the desired name
                        if (tileWithSprite.sprite.name == spriteName)
                        {
                            return tile; // Return the matching tile
                        }
                    }
                }
            }
        }

        // Return null if no matching tile was found
        return null;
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
            SelectTile(true);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow)) {
            MoveCurrentTile(-1, 0, true);
            SelectTile();
        } else if (Input.GetKeyDown(KeyCode.RightArrow)) {
            MoveCurrentTile(1, 0, true);
            SelectTile();
        } else if (Input.GetKeyDown(KeyCode.UpArrow)) {
            MoveCurrentTile(0, 1, true);
            SelectTile();
        } else if (Input.GetKeyDown(KeyCode.DownArrow)) {
            MoveCurrentTile(0, -1, true);
            SelectTile();
        }

        // Check if a word object is active and listen for input
        if (wordStarted)
        {
            ListenForInput();
        }

        if (Input.GetKey(KeyCode.LeftShift)) {
            if (Input.GetKeyDown(KeyCode.Tab)) {
            TabTiles(-1, 0, false, true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Tab)) {
            TabTiles(1, 0, false);
        }

        // typingCursor.transform.rotation = Quaternion.Euler(0, 0, angleTimer < 0.5 ? -22 : 0);
        // angleTimer = (angleTimer + Time.deltaTime) % 1;
    }


    void SelectTile(bool calledByMouse = false)
    {
        // Spawn a new Word object at the tile's center
        if (currentWord != null)
        {
            // Start the destruction timer to remove the previous word after 0.5 seconds
            currentWord.DestroyAfterDelay();
            MakeTilesTypable();
            currentWord = null;
        }
        filledTiles.Clear();
        // Convert mouse position to world position
        if (calledByMouse) {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0; // Ensure z is 0 since it's a 2D game
            // Convert world position to tile position
            currentTilePos = tilemap.WorldToCell(worldPos);
        }
        currentTileTypable = true;
        currentTile = tilemap.GetTile(currentTilePos) as Tile;
        if (!IsCurrentTileTypable()) {
            currentTile = null;
            return;
        }
        // Get the center of the selected tile
        tileCenter = tilemap.GetCellCenterWorld(currentTilePos);

        wordStarted = true;
        MoveTypingCursor();
    }

    void MoveCurrentTile(int xAdjust, int yAdjust = 0, bool arrowKeyMovement = false) 
    {
        var pos = currentTilePos + new Vector3Int(xAdjust, yAdjust, 0);
        var tile = tilemap.GetTile(pos) as Tile;
        if (tile == null || !IsTileTypable(tile)) {
            currentTileTypable = false;
            if (arrowKeyMovement)
            {
                SearchFreeTile(xAdjust, yAdjust);
            }
        } else {
            currentTileTypable = true;
            currentTile = tile;
            // if (xAdjust < 0) {
            //     filledTiles.Remove(currentTilePos);
            // } else {
            //     filledTiles.Add(currentTilePos);
            // }
            currentTilePos = pos;
            currentTile.color = Color.green;
            MoveTypingCursor();
        }
        
    }

    void SearchFreeTile(int xAdjust, int yAdjust = 0)
    {
        var nextTilePos = currentTilePos + new Vector3Int(xAdjust, yAdjust, 0);
        while (tilemap.HasTile(nextTilePos))
        {
            var nextTile = tilemap.GetTile(nextTilePos) as Tile;
            if (IsTileTypable(nextTile))
            {
                currentTileTypable = true;
                currentTile = nextTile;

                currentTilePos = nextTilePos;
                currentTile.color = Color.green;
                SelectTile();
                MoveTypingCursor();
                break;
            }
            else
            {
                nextTilePos = nextTilePos + new Vector3Int(xAdjust, yAdjust, 0);
            }
        }
    }

    void TabTiles(int xAdjust, int yAdjust, bool nextRow, bool shift=false)
    {
        bool foundLocked = false;
        bool foundSecondLocked = false;
        bool foundFree = false;
        bool atEnd = false;
        int prevHalfway = -1;
        var nextTilePos = currentTilePos + new Vector3Int(xAdjust, yAdjust, 0);

        if (nextRow && !shift) {
            //Debug.Log(tilemap.cellBounds.xMin);
            nextTilePos = new Vector3Int(tilemap.cellBounds.xMin, currentTilePos.y, 0) + new Vector3Int(xAdjust, yAdjust, 0);
            //Debug.Log(tilemap.HasTile(nextTilePos));
        } else if (nextRow && shift) {
            //Debug.Log(tilemap.cellBounds.xMin);
            nextTilePos = new Vector3Int(tilemap.cellBounds.xMax - 1, currentTilePos.y, 0) + new Vector3Int(xAdjust, yAdjust, 0);
            //Debug.Log(tilemap.HasTile(nextTilePos));
        }

        /*if (halfway == 0)
        {
            prevHalfway = halfway;
            halfway = HalfTab(nextTilePos, xAdjust);
            Debug.Log(halfway);
        }
        if (halfway == 1 || (halfway == 2 && prevHalfway != 0))
        {*/
            if (tilemap.cellBounds.yMin > nextTilePos.y || tilemap.cellBounds.yMax < nextTilePos.y) {
                //Debug.Log("at end");
                atEnd = true;
            }
            while (tilemap.HasTile(nextTilePos) && !atEnd)
            {
                //Debug.Log("going through tiles in row: " + nextTilePos.y);
                var nextTile = tilemap.GetTile(nextTilePos) as Tile;
                if (IsTileTypable(nextTile) && foundLocked && !shift)
                {
                    currentTileTypable = true;
                    currentTile = nextTile;

                    currentTilePos = nextTilePos;
                    currentTile.color = Color.green;
                    SelectTile();
                    MoveTypingCursor();
                    prevHalfway = halfway;
                    halfway = 0;
                    break;
                }
                else if (!IsTileTypable(nextTile) && foundLocked && foundFree && shift)
                {
                    nextTilePos =  nextTilePos - new Vector3Int(xAdjust, 0, 0);
                    nextTile = tilemap.GetTile(nextTilePos) as Tile;

                    currentTileTypable = true;
                    currentTile = nextTile;

                    currentTilePos = nextTilePos;
                    currentTile.color = Color.green;
                    SelectTile();
                    MoveTypingCursor();
                    prevHalfway = halfway;
                    halfway = 0;
                    break;
                }
                else if (IsTileTypable(nextTile) && !foundLocked)
                {
                    nextTilePos = nextTilePos + new Vector3Int(xAdjust, 0, 0);
                }
                else if (IsTileTypable(nextTile) && foundLocked)
                {
                    foundFree = true;
                    nextTilePos = nextTilePos + new Vector3Int(xAdjust, 0, 0);
                }
                else if (!IsTileTypable(nextTile) && !foundLocked)
                {
                    foundLocked = true;
                    nextTilePos = nextTilePos + new Vector3Int(xAdjust, 0, 0);
                }
                else if (!IsTileTypable(nextTile) && foundLocked && !foundFree)
                {
                    nextTilePos = nextTilePos + new Vector3Int(xAdjust, 0, 0);
                }
            }
            if (!tilemap.HasTile(nextTilePos) && !atEnd) {
                //Debug.Log("going to next row: " + (nextTilePos.y - 1));
                if (!shift) {
                    TabTiles(xAdjust, yAdjust - 1, true, shift);
                } else {
                    TabTiles(xAdjust, yAdjust + 1, true, shift);
                }
                
            }
        //}
    }

    int HalfTab(Vector3Int nextTilePos, int xAdjust)
    {
        int counter = 0;
        if (IsCurrentTileTypable())
        {
            counter += 1;
        }
        if (tilemap.HasTile(nextTilePos))
        {
            var nextTile = tilemap.GetTile(nextTilePos) as Tile;
            while (IsTileTypable(nextTile))
            {
                counter += 1;
                nextTilePos += new Vector3Int(xAdjust, 0, 0);
                nextTile = tilemap.GetTile(nextTilePos) as Tile;
            }
        }
        if (counter > 1)
        {
            counter /= 2;
            Debug.Log(counter);
            Debug.Log(currentTilePos);
            currentTilePos += new Vector3Int(counter * xAdjust, 0, 0);
            Debug.Log(currentTilePos);
            currentTile = tilemap.GetTile(currentTilePos) as Tile;
            currentTile.color = Color.green;
            SelectTile();
            MoveTypingCursor();
            return 2;
        }
        else
        {
            return 1;
        }
    }

    bool IsTileTypable(Tile tile)
    {
        if (tile == null) {
            return false;
        } 
        if (!(tile.sprite != null)) {
            return false;
        } 
        if (!(tile.sprite.name == typableSpriteName)) {
            return false;
        } 
        return true;
    }

    void MakeTilesUntypable()
    {
        foreach (var tilePos in filledTiles)
        {   
            tilemap.SetTile(tilePos, untypableTile);
        }
        filledTiles.Clear();
    }

    void MakeTilesTypable()
    {
        foreach (var tilePos in filledTiles)
        {   
            tilemap.SetTile(tilePos, typableTile);
        }
        filledTiles.Clear();
    }

    bool IsCurrentTileTypable() 
    {
        return currentTileTypable && IsTileTypable(currentTile); 
    }

    void MoveTypingCursor()
    {
        typingCursor.transform.position = tilemap.GetCellCenterWorld(currentTilePos);
        //Debug.Log(currentTilePos);
    }

    void ResetCursor(Player player)
    {
        //MoveCurrentTile(-1 * filledTiles.Count);
        currentTilePos = initialCursorPos;
        Tween.Delay(duration: 0.1f, () => SelectTile());
    }

    void OnCurrentWordSolidified()
    {
        currentWord = null;
        filledTiles.Add(currentTilePos);
        MakeTilesUntypable();
        MoveCurrentTile(1);
        SelectTile();
    }

    void ListenForInput()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\n' || c == '\r' || c == ' ') // Handle enter or space
            {
                // Is currentWord nonnull and not dissolving? if so, solidify
                if (currentWord != null ? !currentWord.dissolving : false) {
                    bool solidified = currentWord.Solidify(); // Finalize the word
                    if (!solidified) {
                        wordStarted = false;
                        if (!currentTileTypable)
                        {
                            MoveCurrentTile(-(filledTiles.Count) + 1);
                            SelectTile();
                        }
                        else
                        {
                            MoveCurrentTile(-(filledTiles.Count));
                            SelectTile();
                        }
                    }
                }
            }
            else if (c == '\b')
            {
                if (currentWord.GetLength() > 0 && IsCurrentTileTypable()) {
                    MoveCurrentTile(-1);
                } else {
                    if (currentWord.GetLength() >= 0) {
                        currentTileTypable = true;
                    }
                }
                currentWord.Backspace();
                filledTiles.Remove(currentTilePos);

            } 
            else if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' ) 
            {
                if (IsCurrentTileTypable()) {
                    if (currentWord == null) {
                        GameObject newTextObject = Instantiate(wordPrefab, tileCenter + tileSizeOffset, Quaternion.identity);
                        currentWord = newTextObject.GetComponent<Word>();
                        currentWord.UpdateText("");
                    }
                    currentWord.AddCharacter(c);
                    filledTiles.Add(currentTilePos);
                }
                MoveCurrentTile(1);                    
            }
        }
    }

}
