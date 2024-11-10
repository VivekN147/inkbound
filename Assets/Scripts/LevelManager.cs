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
    [SerializeField] private float camTransitionSpeed = 0.75f;
    [SerializeField] public Transform camStartPos;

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
        Instance.gameRunSpeed = 0.5f;
        Tween.PositionX(sceneCamera, camTargetX, duration: camTransitionSpeed, ease: Ease.Linear)
            .OnComplete(() => { Instance.gameRunSpeed = 1; });

        Tween.PositionY(sceneCamera, camTargetY, duration: camTransitionSpeed, ease: Ease.Linear)
            .OnComplete(() => { Instance.gameRunSpeed = 1; });
    }
    
    /// <summary>
    /// newCamPosition : Vector3
    ///     Represents the new camera position for the camera within the level
    /// </summary>
    /// <param name="newCamPosition"></param>
    public void CameraTransition(Vector3 newCamPosition)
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
        Debug.Log("RESETTING LEVEL");
    }

    public AsyncOperation ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        return SceneManager.LoadSceneAsync(Instance.sceneIndex+1);
    }

    public void ResetCamera()
    {
        if(camStartPos != null)
        {
            CameraTween(camStartPos.position.x, camStartPos.position.y);
        }
        else
        {
            CameraTween(0, 0);
        }
    }

}