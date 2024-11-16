using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;
using System;

public class ChandelierFall : MonoBehaviour
{
    public float endValue = -60f;
    private bool triggeredChandelier;

    public Transform startPos;
    private Tween chandelierTween;

    private void Update()
    {
        LevelManager.OnLevelRestart += LevelManager_OnLevelRestart;
    }

    private void LevelManager_OnLevelRestart(LevelManager obj)
    {
        // Resets position of chandelier
        //chandelierTween.Stop();
        //this.transform.position = startPos.position;
        chandelierTween.Stop();
        if (this.transform.position.y != startPos.position.y)
        {
            //Tween.PositionY(this.transform, endValue: startPos.position.y, duration: 0.01f, ease: Ease.Linear);

            /*chandelierTween.Complete();
            this.transform.position = startPos.position;*/
            Debug.Log("STOPPED");
            this.transform.position = startPos.position;
        }
        triggeredChandelier = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag=="Player" && !triggeredChandelier)
        {
            triggeredChandelier = true;
            chandelierTween = Tween.PositionY(transform, endValue: endValue, duration: 0.95f, ease: Ease.InCubic)
                .OnComplete(() => Debug.Log("Completed"));
        }
    }

    // Restart Level when chandelier falls ONTO player
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player")
        {
            Debug.Log("Collided with player");
            chandelierTween.Stop();
            
            LevelManager.Instance.RestartLevel();
        }
    }


}
