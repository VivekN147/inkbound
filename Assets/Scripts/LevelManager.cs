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
    [SerializeField] private float camTransitionSpeed = 0.75f;
    
    public static LevelManager Instance {get; private set;} 

    public GameObject[] allWalls = new GameObject[0];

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

        Instance.DetectRestart();
    }

    private void DetectRestart()
    {
        if(Instance.levelPaused && Input.GetKeyDown(KeyCode.Return))
        {
            Instance.RestartLevel();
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
        if(newCamPosition.x != sceneCamera.position.x)
        {
            Tween.PositionX(sceneCamera, newCamPosition.x, duration: camTransitionSpeed, ease: Ease.Linear);
        }
    }

    public void RestartLevel()
    {
        // Assuming we want to load scene immediately WITHOUT player intervention
        Player.Instance.Respawn();
        ResetCamera();
        ResetWalls();
    }

    public AsyncOperation ToggleNextLevel()
    {
        // Detect if this is the last level
        // TODO: Handle scene transition first
        return SceneManager.LoadSceneAsync(Instance.sceneIndex+1);
    }

    public void ResetCamera()
    {
        print("Resetting camera position");
        Tween.PositionX(sceneCamera, cameraSartPosition.position.x, duration: camTransitionSpeed / 2f, ease: Ease.Linear);
    }

    private void ResetWalls()
    {
        for(int i = 0; i < this.allWalls.Length; i++)
        {
            this.allWalls[i].SetActive(false);
        }
    }

}