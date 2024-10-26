using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    public GameObject pauseScreen;
    public GameObject pauseUI;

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
        Instance.pauseUI.SetActive(!this.levelPaused);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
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
            Instance.pauseUI.SetActive(!Instance.levelPaused);
        }

        Instance.DetectRestart();
    }

    private void DetectRestart()
    {
        if(Instance.levelPaused && Input.GetKeyDown(KeyCode.Return))
        {
            Instance.RestartLevel();
        }
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        Player.Instance.Respawn();
        OnLevelRestart?.Invoke(Instance);

        if (Instance.levelPaused) {
            Time.timeScale = 1.0f;
            Instance.pauseScreen.SetActive(false);
            Instance.pauseUI.SetActive(true);
            Instance.levelPaused = false;
        }
    }

    public void ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        SceneManager.LoadScene(Instance.sceneIndex+1);
    }


    // Pause menu buttons
    public void ResumeGame()
    {
        Time.timeScale = 1.0f;
        Instance.pauseScreen.SetActive(false);
        Instance.pauseUI.SetActive(true);
        Instance.levelPaused = false;
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame() 
    {
        Application.Quit();
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        Instance.pauseScreen.SetActive(true);
        Instance.pauseUI.SetActive(false);
        Instance.levelPaused = true;
    }

}