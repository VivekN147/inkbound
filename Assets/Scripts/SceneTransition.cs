using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class SceneTransition : MonoBehaviour
{

    public EndLevel endLevel;
    public SpriteRenderer backgroundImg;

    public float fadeInTime = 0.5f;


    private void Start()
    {
        Color backgroundColor = backgroundImg.color;

        Debug.Log("Changing transparency");
        Tween.Custom(1, 0, fadeInTime, onValueChange: newVal => {
            Debug.Log(newVal);
            backgroundImg.color = new Color(1, 1, 1, newVal);
            //Debug.Log(backgroundImg.color.a);
        });
    }

    public void ToggleNextLevel()
    {
        Debug.Log("Toggling next level");
        //loadSceneStatus.allowSceneActivation = true;
        endLevel.ToggleNextLevel();
    }
}
