using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager_L3 : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        LevelManager.Instance.sceneCamera.position = new Vector3(Player.Instance.transform.position.x, 0, -10);
    }
}
