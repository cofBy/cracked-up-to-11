using UnityEngine;

public class breakable : MonoBehaviour
{
    [Header("neededSpeed")]
    public float minBreakSpeed;

    [Header("ui")]
    public GameObject speedUI;
    public player player;
    GameObject speedInstance;

    void Start()
    {
        speedInstance = Instantiate(speedUI, transform);
    }

    void Update()
    {
        speedInstance.transform.GetChild(0).GetChild(0).eulerAngles = Vector3.forward * Mathf.LerpUnclamped(90.0f, -90.0f, minBreakSpeed / player.absMaxSpeed);
        speedInstance.transform.eulerAngles = new Vector3(45, -45, 0);
        speedInstance.transform.position = transform.position + new Vector3(3, 3, -3);
    }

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
