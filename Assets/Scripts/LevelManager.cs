using PrimeTween;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    public GameObject pauseScreen;

    public Transform sceneCamera;
    public Transform cameraSartPosition;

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

    /// <summary>
    /// newCamPosition : Vector3
    ///     Represents the new camera position for the camera within the level
    /// </summary>
    /// <param name="newCamPosition"></param>
    public void CameraTransition(Vector3 newCamPosition)
    {
        // Translates the camera with Tween
        Tween.PositionX(sceneCamera, newCamPosition.x, duration: 1, ease: Ease.Linear);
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

    public void ResetCamera()
    {
        print("Resetting camera position");
        Tween.PositionX(sceneCamera, cameraSartPosition.position.x, duration: 1, ease: Ease.Linear);
    }

}