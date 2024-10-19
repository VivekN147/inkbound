using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    public GameObject pauseScreen;

    private int sceneIndex = -1;
    [SerializeField] private bool levelPaused;
    
    public static LevelManager Instance {get; private set;}
    public static event Action<LevelManager> OnLevelRestart;

    private void Awake()
    {
        // Ensure that only one instance exists
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Destroy duplicates
        }
        Time.timeScale = 1.0f;
        Instance.levelPaused = false;
        Instance.sceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        Instance.pauseScreen.SetActive(this.levelPaused);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        Instance.DetectRestart();
    }

    private void TogglePause()
    {
        Instance.levelPaused = !Instance.levelPaused;
        if (!Instance.levelPaused)
        {
            Time.timeScale = 1.0f;
        }
        else
        {
            // Sets time scale to 0 ==> pauses the game
            Time.timeScale = 0;
        }
        Instance.pauseScreen.SetActive(Instance.levelPaused);
    }

    private void DetectRestart()
    {
        if(Instance.levelPaused && Input.GetKeyDown(KeyCode.Return))
        {
            Instance.RestartLevel();
            TogglePause();
        }
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        Player.Instance.Respawn();
        OnLevelRestart?.Invoke(Instance);
    }

    public void ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        SceneManager.LoadScene(Instance.sceneIndex+1);
    }


}