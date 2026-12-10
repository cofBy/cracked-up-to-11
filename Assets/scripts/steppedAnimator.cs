using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SteppedAnimator : MonoBehaviour
{
    public float targetFps;
    float stepInterval;

    Animator anim;
    float timer;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        anim.enabled = false;

        stepInterval = 1f / targetFps;
    }

    private void Update()
    {
        if (targetFps <= 0f) return;

        timer += Time.deltaTime;

        if (timer >= stepInterval)
        {
            anim.Update(stepInterval);
            timer %= stepInterval;
        }
    }
}