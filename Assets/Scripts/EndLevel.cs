using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class contains the code that is called when the player enters the success trigger.
/// </summary>
public class EndLevel : MonoBehaviour
{

    public LevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            levelManager.ToggleNextLevel();
        }
    }
}
