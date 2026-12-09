using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("follow")]
    public float speed;
    public CharacterController controller;
    bool angry;

    [Header("line of sight")]
    public Transform target;
    public float maxCheckDistance;
    public LayerMask playerMask;
    bool hasLineOfSight;

    [Header("damage")]
    public float speedDecrease;
    public float checkDistance;

    void Update()
    {
        RaycastHit hit = new RaycastHit();
        Physics.Raycast(transform.position, target.position - transform.position, out hit);
        hasLineOfSight = hit.collider != null && hit.collider.transform == target && hit.distance < maxCheckDistance;
        if (hasLineOfSight)
        {
            angry = true;
        }

        if (angry)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            controller.Move(new Vector3(dir.x, 0.0f, dir.z) * speed * Time.deltaTime);
            if (hit.collider.transform == target && hit.distance < checkDistance)
            {
                Debug.Log("hit this fella");
            }
            
        }
    }
}
