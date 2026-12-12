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
            FEEL.PlaySound(GetComponent<MeshFilter>().mesh.name == "slotMachine Instance" ? "metal breaking" : "wood breaking");
            if (other.TryGetComponent(out player playerComponent))
            {
                playerComponent.breaksInRow += 1;
            }
        }
    }
}
