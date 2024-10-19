using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class provides the code to handle transitions of the camera between levels
/// </summary>
public class TransitionCamera : MonoBehaviour
{

    [SerializeField] private Transform camPosition;
    public int wallIndex;
    public LevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(this.tag == "WallTrigger" && other.tag == "Player")
        {
            LevelManager.Instance.allWalls[wallIndex].SetActive(true);

        }
        else if(this.tag != "WallTrigger" && other.tag == "Player")
        {
            levelManager.CameraTransition(camPosition.position);
        }
    }
}
