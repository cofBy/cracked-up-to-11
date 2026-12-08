using UnityEngine;

public class breakable : MonoBehaviour
{
    [Header("neededSpeed")]
    public float minBreakSpeed;

    public void hit(float speed, GameObject other)
    {
        if(speed > minBreakSpeed)
        {
            Destroy(gameObject);

            if (other.TryGetComponent(out player playerComponent))
            {
                playerComponent.breaksInRow += 1;
            }
        }
    }
}
