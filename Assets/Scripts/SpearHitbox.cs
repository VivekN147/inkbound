using System.Collections;
using PrimeTween;
using UnityEngine;

public class SpearHitbox : MonoBehaviour
{
    float startY;
    // Start is called before the first frame update
    void Start()
    {
        startY = transform.position.y;
        StartCoroutine(ThrustCoroutine());
    }

    private IEnumerator ThrustCoroutine()
    {
        // from KnightMarch, idk how to not hard code it
        float spearThrustCooldown = 5f;

        float delayThrust = 0.5f;
        float thrusting = 0.5f;
        float pause = 0.5f;
        float unthrust = 0.5f;

        float knightAnimationTime = delayThrust + thrusting + pause + unthrust;

        while (true)
        {
            float currentTime = TimerManager.Instance.GetTimeElapsed();

            bool isThrusting = currentTime % spearThrustCooldown <= knightAnimationTime;
            // start when knights are thrusting
            if (isThrusting)
            {
                Tween.PositionY(transform, transform.position.y + 100, thrusting);
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
}
