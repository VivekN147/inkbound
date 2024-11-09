using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    // Referenced GameObject components:
    public GameObject pauseScreen;

    public Transform sceneCamera;

    private int sceneIndex = -1;
    [SerializeField] private bool levelPaused;
    [SerializeField] private float camTransitionSpeed = 0.65f;
    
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

    private void CameraTween(float camTargetX, float camTargetY)
    {
        if (Math.Abs(sceneCamera.transform.position.x - camTargetX) + Math.Abs(sceneCamera.transform.position.y - camTargetY) > 0.5f)
        {
            Instance.gameRunSpeed = 0;
            Tween.Position(sceneCamera, new Vector3(camTargetX, camTargetY, -10), duration: camTransitionSpeed, ease: Ease.Linear)
                .OnComplete(() => { Instance.gameRunSpeed = 1; });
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
        CameraTween(newCamPosition.x, newCamPosition.y);
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        Player.Instance.Respawn();
        ResetCamera();
        OnLevelRestart?.Invoke(Instance);
    }

    public void ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        SceneManager.LoadScene(Instance.sceneIndex+1);
    }

    public void ResetCamera()
    {
        CameraTween(0, 0);
    }

}