using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class SoundController : MonoBehaviour
{

    public static SoundController Instance { get; private set; }

    private AudioSource backgroundMusic;
    public float transitionDuration = 0.75f;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        this.backgroundMusic = GetComponent<AudioSource>();
        this.FadeMusic(0, 1);
    }

    public void FadeMusic(float startVol, float endVol)
    {
        if(this.backgroundMusic != null)
        {
            Tween.Custom(startVol, endVol, duration: transitionDuration, onValueChange: newVal =>
            {
                this.backgroundMusic.volume = newVal;
            });
        }
    }
}
