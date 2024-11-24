using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject pauseUI;

    public Transform sceneCamera;

    private int sceneIndex = -1;
    [SerializeField] private bool levelPaused;
    [SerializeField] private bool levelCompleted;
    [SerializeField] private float camTransitionSpeed = 0.75f;
    [SerializeField] public Transform camStartPos;

    public float currentLevelSpeed = 1;
    public float gameRunSpeed = 1;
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

    private void Start()
    {
        this.gameRunSpeed = this.currentLevelSpeed;
        // Force resolution to 1920x1080 for a 16:9 aspect ratio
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

    private void CameraTween(float camTargetX, float camTargetY)
    {
        if (Math.Abs(sceneCamera.transform.position.x - camTargetX) + Math.Abs(sceneCamera.transform.position.y - camTargetY) > 0.5f)
        {
            Instance.gameRunSpeed = 0;
            Tween.Position(sceneCamera, new Vector3(camTargetX, camTargetY, -10), duration: camTransitionSpeed, ease: Ease.Linear)
                .OnComplete(() => { Instance.gameRunSpeed = this.currentLevelSpeed; });
        }
    }
    
    /// <summary>
    /// newCamPosition : Vector3
    ///     Represents the new camera position for the camera within the level
    /// </summary>
    /// <param name="newCamPosition"></param>
    public void CameraTransition(Vector2 newCamPosition)
    {
        // Translates the camera with Tween
        if(newCamPosition.x != sceneCamera.position.x)
        {
            Tween.PositionX(sceneCamera, newCamPosition.x, duration: camTransitionSpeed, ease: Ease.Linear);
        }
        if(newCamPosition.y != sceneCamera.position.y)
        {
            Tween.PositionY(sceneCamera, newCamPosition.y, duration: camTransitionSpeed, ease: Ease.Linear);
        }
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        Player.Instance.Respawn();
        ResetCamera();
        OnLevelRestart?.Invoke(Instance);

        if (Instance.levelPaused) {
            Time.timeScale = 1.0f;
            Instance.pauseScreen.SetActive(false);
            Instance.pauseUI.SetActive(true);
            Instance.levelPaused = false;
        }
    }

    public AsyncOperation ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        levelCompleted = true;
        if (NarrationText.Instance != null) {
            NarrationText.Instance.FadeText(1, 0);
        }
        return SceneManager.LoadSceneAsync(Instance.sceneIndex+1);
    }

    public void ResetCamera()
    {
        if(camStartPos == null)
        {
            CameraTween(0, 0);
        }
        else
        {
            CameraTween(camStartPos.position.x, camStartPos.position.y);
        }
    }

    // Pause menu buttons
    public void ResumeGame()
    {
        Time.timeScale = 1.0f;
        Instance.pauseScreen.SetActive(false);
        Instance.pauseUI.SetActive(true);
        Instance.levelPaused = false;
        Console.WriteLine("resume pressed");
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

    public bool IsLevelCompleted()
    {
        return this.levelCompleted;
    }

}