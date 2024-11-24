using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class KnightSpawner_L4 : MonoBehaviour
{
    [SerializeField] private GameObject knightPrefab;
    [SerializeField] private bool spawnOnTimer = false;
    [SerializeField] private bool doubleSpawn = false;
    [SerializeField] private int spawnInterval = 200;

    private float _spawnTimer = 0;

    private bool triggerSpawned = false;
    // Start is called before the first frame update
    void OnEnable(){
        LevelManager.OnLevelRestart += ResetSpawner;
        
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= ResetSpawner;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnOnTimer)
        {
            _spawnTimer += 1 * Time.deltaTime * 60.0f;
            if (_spawnTimer > spawnInterval)
            {
                SpawnKnight();
                _spawnTimer = 0;
            }
        }
    }

    void SpawnKnight()
    {
        Instantiate(knightPrefab, transform.position, Quaternion.identity);
    }

    public void ResetSpawner(LevelManager levelManager)
    {
        triggerSpawned = false;
    }
    
    
    private void OnTriggerEnter2D(Collider2D other) {
        if (!triggerSpawned && other.CompareTag("Player"))
        {
            triggerSpawned = true;
            SpawnKnight();
            if (doubleSpawn)
            {
                Tween.Delay(1.0f, () => SpawnKnight());
            }
        }
    }
}
