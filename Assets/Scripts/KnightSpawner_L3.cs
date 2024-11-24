/*using System;
using System.Collections;
using System.Collections.Generic;
<<<<<<< HEAD
using Codice.Client.BaseCommands;*/
=======
// using Codice.Client.BaseCommands;
>>>>>>> main
using UnityEngine;

public class KnightSpawner_L3 : MonoBehaviour
{
    [SerializeField] private GameObject knightPrefab;
    // Start is called before the first frame update
    private float spawnIntervalWidth = 22.0f;
    private float lastSpawnPosition;
    private float firstSpawnPosition;
    void Start()
    {
        lastSpawnPosition = Player.Instance.transform.position.x + spawnIntervalWidth;
        firstSpawnPosition = Player.Instance.transform.position.x + spawnIntervalWidth;
    }

    void Update()
    {
        if (Player.Instance.isMoving)
        {
            transform.position = new Vector2(LevelManager.Instance.sceneCamera.transform.position.x + 100,
                transform.position.y);
            if (transform.position.x - lastSpawnPosition >= spawnIntervalWidth)
            {
                lastSpawnPosition = transform.position.x;
                Instantiate(knightPrefab, transform.position, Quaternion.identity);
            }
        }
    }
    void OnEnable(){
        LevelManager.OnLevelRestart += ResetEvent;
        
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= ResetEvent;
    }

    public void ResetEvent(LevelManager levelManager)
    {
        LevelManager.Instance.sceneCamera.position = new Vector3(firstSpawnPosition, 0, -10);
        transform.position = new Vector3(firstSpawnPosition, transform.position.y, transform.position.z);
        lastSpawnPosition = firstSpawnPosition;
    }
}
