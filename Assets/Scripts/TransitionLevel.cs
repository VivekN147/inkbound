using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class provides the code to handle transitions of the camera between levels
/// </summary>
public class TransitionLevel : MonoBehaviour
{

    [SerializeField] private Transform camPosition;
    [SerializeField] private bool sectionCompleted = false;

    public LevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!sectionCompleted && other.tag == "Player")
        {
            levelManager.CameraTransition(camPosition.position);
            sectionCompleted = true;
        }
    }
}
