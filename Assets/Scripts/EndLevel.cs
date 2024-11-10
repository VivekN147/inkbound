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
    public Transform pageTransform;
    public Transform pageEndPosition;


    /*
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            // TODO: Initiate beige/sandy brown layer below the current level to represent the "next page"

            // Obtain current status when loading scene ==> prevent from loading immediately
            AsyncOperation loadSceneStatus = LevelManager.Instance.ToggleNextLevel();
            loadSceneStatus.allowSceneActivation = false;

            // Initiate rollCorner animation
            // TODO: Create static file to store hash values of all animation parameters
            Tween.Custom(0, 4, duration: 0.5f, onValueChange: newVal => {
                pageCornerAnimator.SetFloat("rollCorner", newVal);
            });
        }
    }

    // Translates the scroll UI across the page ==> called at the end of the pageCorner animation
    public void FlipPage()
    {
        Tween.PositionX(pageTransform, pageEndPosition.position.x, duration: pageTransitionSpeed, ease: Ease.Linear);
    }
    */
}
