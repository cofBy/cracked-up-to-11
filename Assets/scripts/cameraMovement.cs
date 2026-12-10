using UnityEngine;

public class cameraMovement : MonoBehaviour
{
    [Header("player following")]
    public player target;
    public Vector3 offset;
    public float lookAhead;
    public float horizontalSway;
    public float speed;
    Vector3 vel;

    void Update()
    {
        Vector3 sway = Input.GetAxis("Horizontal") * Vector3.right * horizontalSway;
        Vector3 aheadVector = target.controller.velocity * lookAhead;
        Vector3 followPoint = target.transform.position + aheadVector + sway;

        transform.position = Vector3.SmoothDamp(transform.position, followPoint + offset, ref vel, speed);
    }
}
