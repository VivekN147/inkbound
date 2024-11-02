using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class ChandelierFall : MonoBehaviour
{
    public float delayTime = 10f;

    // Start is called before the first frame update
    void Start() {
        Tween.Delay(duration: delayTime, () => {
            Tween.PositionY(transform, endValue: -10, duration: 0.75f, ease: Ease.InCubic);
        });
    }
}
