using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }
    private float timeElapsed;

    // Not sure whether to use awake or start
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Not sure if I need this line since this only matters for level 3
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);  // prevent duplicate instances
        }
    }
    void OnEnable()
    {
        LevelManager.OnLevelRestart += TimerResetEvent;
    }

    void OnDisable()
    {
        LevelManager.OnLevelRestart -= TimerResetEvent;
    }

    void TimerResetEvent(LevelManager levelManager)
    {
        timeElapsed = 0;
    }
    // Update is called once per frame
    private void Update()
    {
        timeElapsed += Time.deltaTime;
    }
    public float GetTimeElapsed()
    {
        return timeElapsed;
    }
}
