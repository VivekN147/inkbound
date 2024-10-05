using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    
    private int sceneIndex = -1;

    void Awake()
    {
        this.sceneIndex = SceneManager.GetActiveScene().buildIndex;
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