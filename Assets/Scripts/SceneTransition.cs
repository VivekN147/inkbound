using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransition : MonoBehaviour
{

    public EndLevel endLevel;
    public SpriteRenderer backgroundImg;

    public void ToggleNextLevel()
    {
        Debug.Log("Toggling next level");
        //loadSceneStatus.allowSceneActivation = true;
        endLevel.ToggleNextLevel();
    }
}
