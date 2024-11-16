using PrimeTween;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class contains the code that is called when the player enters the success trigger.
/// It handles scene transitions from one level to the next
/// </summary>
public class EndLevel : MonoBehaviour
{

    public float pageTransitionSpeed;
    public Animator pageCornerAnimator;
    private AsyncOperation loadSceneStatus;

    /*
    public static EndLevel Instance { get; private set; }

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
    }
    */

    /*
    private void Update()
    {
        if(loadSceneStatus != null)
            Debug.Log(loadSceneStatus.progress);
    }
    */

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            // TODO: Initiate beige/sandy brown layer below the current level to represent the "next page"

            // Obtain current status when loading scene ==> prevent from loading immediately
            loadSceneStatus = LevelManager.Instance.ToggleNextLevel();
            loadSceneStatus.allowSceneActivation = false;

            // Initiate rollCorner animation
            // TODO: Create static file to store hash values of all animation parameters
            pageCornerAnimator.SetTrigger("playTransition");
        }
    }

    public void ToggleNextLevel()
    {
        Debug.Log(loadSceneStatus.isDone);
        loadSceneStatus.allowSceneActivation = true;
    }
}
