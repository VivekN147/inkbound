using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransition : MonoBehaviour
{

    // TODO: Change EndLevel.cs to a singleton
    //public EndLevel endLevel;

    public void ToggleNextLevel()
    {
        Debug.Log("Toggling next level");
        //loadSceneStatus.allowSceneActivation = true;
        EndLevel.Instance.ToggleNextLevel();
    }
}
