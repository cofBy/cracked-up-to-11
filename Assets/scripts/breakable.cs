using UnityEngine;

public class breakable : MonoBehaviour
{
    [Header("neededSpeed")]
    public float minBreakSpeed;

    public void hit(float speed)
    {
        if(speed > minBreakSpeed)
        {
            Destroy(gameObject);
        }
    }
}
