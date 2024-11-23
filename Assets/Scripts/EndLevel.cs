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

    public Animator pageCornerAnimator;
    private AsyncOperation loadSceneStatus;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && loadSceneStatus == null)
        {

            // Obtain current status when loading scene ==> prevent from loading immediately
            loadSceneStatus = LevelManager.Instance.ToggleNextLevel();
            loadSceneStatus.allowSceneActivation = false;

            pageCornerAnimator.SetTrigger("playTransition");
        }
    }

    public void ToggleNextLevel()
    {
        // Debug.Log(loadSceneStatus.isDone);
        // Debug.Log(loadSceneStatus.progress);
        // loadSceneStatus.allowSceneActivation = true;
        loadSceneStatus.allowSceneActivation = true;
    }
}
