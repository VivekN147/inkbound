using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class provides the code to handle transitions of the camera between levels
/// </summary>
public class TransitionCamera : MonoBehaviour
{

    [SerializeField] private Transform camPosition;
    public LevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            levelManager.CameraTransition(camPosition.position);
        }
    }
}
