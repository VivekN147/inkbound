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
    public Player player;
    public string wordPrefabAddress; 
    public string typableSpriteName = "tileset_0";
    public string untypableSpriteName = "tileset_1";
    public Vector3Int initialCursorPos;
    public Vector3Int initialCursorPos2;
    public List<Vector3Int> firstTiles = new List<Vector3Int>();
    public int paneSeparator;
    public int paneSeparator2;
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
    private Vector3Int wordStartTilePos;
    private bool wordStarted = false;
    delegate bool CompareDelegate(int x, int y);
    private bool canMove = true;
    private bool secondPosReached = false;
    private bool leftOverTiles = false;
    private float countdown = 0.075f;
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
        wordStartTilePos = initialCursorPos;
        //Debug.Log(currentTilePos);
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
        // Debug.Log("Pos: " + currentTilePos);
        // Check for mouse click
        if (Input.GetMouseButtonDown(0))
        {
            SelectTile(true);
        }

        if (canMove)
        {
            if (Input.GetKey(KeyCode.LeftArrow)) {
                MoveCurrentTile(-1, 0, true);
                SelectTile();
            } else if (Input.GetKey(KeyCode.RightArrow)) {
                MoveCurrentTile(1, 0, true);
                SelectTile();
            } else if (Input.GetKey(KeyCode.UpArrow)) {
                MoveCurrentTile(0, 1, true);
                SelectTile();
            } else if (Input.GetKey(KeyCode.DownArrow)) {
                MoveCurrentTile(0, -1, true);
                SelectTile();
            }
        }
        
        if (countdown <= 0)
        {
            canMove = true;
            countdown = 0.075f;
        }
        else
        {
            canMove = false;
            countdown -= Time.deltaTime;
        }

        // Check if a word object is active and listen for input
        if (wordStarted)
        {
            ListenForInput();
        }

        if (paneSeparator != 0 && tilemap.WorldToCell(player.transform.position).x >= paneSeparator && !secondPosReached) {
            currentTilePos = initialCursorPos2;
            SelectTile();
            secondPosReached = true;
        }

        if (Input.GetKey(KeyCode.LeftShift)) {
            if (Input.GetKeyDown(KeyCode.Tab)) {
            TabTiles(-1, Greater, Less, false, false);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Tab)) {
            TabTiles(1, Less, Greater, false, false);
        }

        // typingCursor.transform.rotation = Quaternion.Euler(0, 0, angleTimer < 0.5 ? -22 : 0);
        // angleTimer = (angleTimer + Time.deltaTime) % 1;
    }


    void SelectTile(bool calledByMouse = false)
    {
        // Spawn a new Word object at the tile's center
        if (currentWord != null)
        {
            currentWord.Dissolve();
            MakeTilesTypable();
            currentWord = null;
        }
        filledTiles.Clear();
        // Convert mouse position to world position
        if (calledByMouse) {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            worldPos.z = 0; // Ensure z is 0 since it's a 2D game
            // Convert world position to tile position
            Tile testTile = tilemap.GetTile(tilemap.WorldToCell(worldPos)) as Tile;
            if (IsTileTypable(testTile)) {
                currentTilePos = tilemap.WorldToCell(worldPos);
            }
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

    CompareDelegate Greater = delegate(int arg1, int arg2) {return arg1 > arg2;};
    CompareDelegate Less = delegate(int arg1, int arg2) {return arg1 < arg2;};

    int TabTiles(int xAdjust, CompareDelegate xComparison, CompareDelegate yComparison, bool restart, bool wordTyped)
    {
        leftOverTiles = false;

        Vector3Int tilePosToCheck = currentTilePos;
        Tile tileToCheck = tilemap.GetTile(tilePosToCheck) as Tile;

        Vector3Int tilePosToLeft = new Vector3Int(tilePosToCheck.x - 1, tilePosToCheck.y, 0);
        Tile tileToLeft = tilemap.GetTile(tilePosToLeft) as Tile;

        int yStart;
        int yEnd;
        int xStart;
        int xEnd;

        if (xAdjust == 1)
        {
            yEnd = tilemap.cellBounds.yMin;
        }
        else
        {
            yEnd = tilemap.cellBounds.yMax;
        }

        if (restart)
        {
            if (xAdjust == 1)
            {
                if (paneSeparator != 0 && tilemap.WorldToCell(player.transform.position).x >= paneSeparator) {
                    xStart = paneSeparator;
                } else {
                    xStart = tilemap.cellBounds.xMin;
                }
                yStart = tilemap.cellBounds.yMax;
            }
            else
            {
                if (paneSeparator != 0 && tilemap.WorldToCell(player.transform.position).x >= paneSeparator) {
                    xStart = tilemap.cellBounds.xMax;
                } else if (paneSeparator != 0) {
                    xStart = paneSeparator;
                } else {
                    xStart = tilemap.cellBounds.xMax;
                }
                yStart = tilemap.cellBounds.yMin;
            }
        }
        else
        {
            xStart = currentTilePos.x;
            yStart = currentTilePos.y;
        }

        if (wordTyped)
        {
            xStart = wordStartTilePos.x;
            yStart = wordStartTilePos.y;
            tilePosToCheck = wordStartTilePos;
            tileToCheck = tilemap.GetTile(tilePosToCheck) as Tile;
        }

        for (int i = yStart; yComparison(i, yEnd); i -= xAdjust)
        {
            if (tilePosToCheck != currentTilePos && (!IsTileTypable(tileToLeft) && IsTileTypable(tileToCheck)))
            {
                currentTilePos = tilePosToCheck;
                currentTile = tileToCheck;

                SelectTile();
                return 0;
            }

            tilePosToCheck = new Vector3Int(tilePosToCheck.x, tilePosToCheck.y - xAdjust, 0);
            tileToCheck = tilemap.GetTile(tilePosToCheck) as Tile;

            tilePosToLeft = new Vector3Int(tilePosToCheck.x - 1, tilePosToCheck.y, 0);
            tileToLeft = tilemap.GetTile(tilePosToLeft) as Tile;
        }

        bool freeGroupEnded = false;

        if (xAdjust == 1)
        {
            yStart = tilemap.cellBounds.yMax;
            yEnd = tilemap.cellBounds.yMin;
            if (paneSeparator != 0 && tilemap.WorldToCell(player.transform.position).x >= paneSeparator) {
                xEnd = tilemap.cellBounds.xMax;
            } else if (paneSeparator != 0) {
                xEnd = paneSeparator;
            } else {
                xEnd = tilemap.cellBounds.xMax;
            }
        }
        else
        {
            yStart = tilemap.cellBounds.yMin;
            yEnd = tilemap.cellBounds.yMax;
            xEnd = tilemap.cellBounds.xMin;
            if (paneSeparator != 0 && tilemap.WorldToCell(player.transform.position).x >= paneSeparator) {
                xEnd = paneSeparator;
            } else {
                xEnd = tilemap.cellBounds.xMin;
            }
        }
        
        for (int i = xStart + xAdjust; xComparison(i, xEnd); i += xAdjust)
        {
            tilePosToCheck = new Vector3Int(i, yStart, 0);
            tileToCheck = tilemap.GetTile(tilePosToCheck) as Tile;

            tilePosToLeft = new Vector3Int(tilePosToCheck.x - 1, tilePosToCheck.y, 0);
            tileToLeft = tilemap.GetTile(tilePosToLeft) as Tile;

            for (int j = yStart; yComparison(j, yEnd); j -= xAdjust)
            {
                if ((tilePosToCheck.y != currentTilePos.y || freeGroupEnded) && (!IsTileTypable(tileToLeft) && IsTileTypable(tileToCheck)))
                {
                    currentTilePos = tilePosToCheck;
                    currentTile = tileToCheck;

                    SelectTile();
                    return 0;
                }

                if (tilePosToCheck.y == currentTilePos.y && !IsTileTypable(tileToCheck))
                {
                    freeGroupEnded = true;
                }

                tilePosToCheck = new Vector3Int(tilePosToCheck.x, tilePosToCheck.y - xAdjust, 0);
                tileToCheck = tilemap.GetTile(tilePosToCheck) as Tile;

                tilePosToLeft = new Vector3Int(tilePosToCheck.x - 1, tilePosToCheck.y, 0);
                tileToLeft = tilemap.GetTile(tilePosToLeft) as Tile;
            }
        }

        for (int i = xStart; xComparison(i, xEnd); i += xAdjust) {
            Vector3Int checkFreeTilePos = new Vector3Int(i, yStart, 0);
            Tile checkFreeTile = tilemap.GetTile(checkFreeTilePos) as Tile;

            for (int j = yStart; yComparison(j, yEnd); j -= xAdjust)
            {
                if (IsTileTypable(checkFreeTile)) {
                    leftOverTiles = true;
                }

                checkFreeTilePos = new Vector3Int(checkFreeTilePos.x, checkFreeTilePos.y - xAdjust, 0);
                checkFreeTile = tilemap.GetTile(checkFreeTilePos) as Tile;
            }
        }
        
        if (leftOverTiles) {
            TabTiles(xAdjust, xComparison, yComparison, true, false);
        }
        return -1;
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
       

        if (tilemap.WorldToCell(player.transform.position).x >= paneSeparator2) {
            foreach (char c in Input.inputString)
            {
                if (c == '\n' || c == '\r' || c == ' ') // Handle enter or space
                {
                    // Is currentWord nonnull and not dissolving? if so, solidify
                    if (currentWord != null && !currentWord.dissolving) {
                        bool solidified = currentWord.Solidify(); // Finalize the word
                        if (!solidified) {
                            currentWord = null;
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
                        else if (!IsTileTypable(currentTile))
                        {
                            TabTiles(1, Less, Greater, false, true);
                        }
                    }
                }
                else if (c == '\b')
                {
                    if (currentWord == null) return;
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
                            if (firstTiles.Contains(currentTilePos))
                            {
                                wordStartTilePos = currentTilePos;
                                Debug.Log(wordStartTilePos + " word started tile pos");
                            }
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

}
