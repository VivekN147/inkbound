using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    public GameObject pauseScreen;

    private int sceneIndex = -1;
    [SerializeField] private bool levelPaused;
    

    private void Awake()
    {
        Time.timeScale = 1.0f;
        this.levelPaused = false;
        this.sceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        pauseScreen.SetActive(this.levelPaused);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            this.levelPaused = !this.levelPaused;
            if (!this.levelPaused)
            {
                Time.timeScale = 1.0f;
            }
            else
            {
                // Sets time scale to 0 ==> pauses the game
                Time.timeScale = 0;
            }
            pauseScreen.SetActive(this.levelPaused);
        }

        this.DetectRestart();
    }

    private void DetectRestart()
    {
        if(this.levelPaused && Input.GetKeyDown(KeyCode.Return))
        {
            this.RestartLevel();
        }
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        SceneManager.LoadScene(this.sceneIndex);
    }

    public void ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        SceneManager.LoadScene(this.sceneIndex+1);
    }


}