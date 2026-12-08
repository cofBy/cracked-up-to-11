using UnityEngine;

public class cameraMovement : MonoBehaviour
{
    [Header("player following")]
    public Transform target;
    public Vector3 offset;
    public float speed;
    Vector3 vel;

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref vel, speed);
    }
}
