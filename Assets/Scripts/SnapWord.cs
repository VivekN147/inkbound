using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SnapWord : MonoBehaviour
{
    public Tilemap tilemap;
    public Camera mainCamera;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    public void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Debug.Log("Hello");
            Vector2 mousePos = Input.mousePosition;
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
            Vector3Int tilePosition = tilemap.WorldToCell(worldPos);
            
            // Calculate the snapped position
            Vector3 snappedPosition = tilemap.GetCellCenterWorld(tilePosition);
            
            // Move the Input Field to the snapped position
            RectTransform rectTransform = GetComponent<RectTransform>();
            rectTransform.position = snappedPosition;
        }
    }
}
