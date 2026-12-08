using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("follow")]
    public float speed;
    public CharacterController controller;

    [Header("line of sight")]
    public Transform target;
    public float maxCheckDistance;
    public LayerMask playerMask;
    bool hasLineOfSight;

    void Update()
    {
        if (hasLineOfSight == false) hasLineOfSight = Physics.Raycast(transform.position, target.position - transform.position, maxCheckDistance, playerMask);
        if (hasLineOfSight)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            controller.Move(new Vector3(dir.x, 0.0f, dir.z) * speed * Time.deltaTime);
        }
    }
}
