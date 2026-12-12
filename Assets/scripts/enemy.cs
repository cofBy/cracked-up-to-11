using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("follow")]
    public float speed;
    public CharacterController controller;
    bool wasAngry;
    bool angry;

    [Header("line of sight")]
    public player target;
    public float maxCheckDistance;
    public LayerMask playerMask;
    bool hasLineOfSight;

    [Header("damage")]
    public float speedDecrease;
    public float checkDistance;
    public float stunTime;
    float stunTimer;

    [Header("polish")]
    public Animator anim;

    void Update()
    {
        Vector3 dir = (target.transform.position - transform.position).normalized;
        dir.y = 0;

        RaycastHit hit = new RaycastHit();
        Physics.Raycast(transform.position, dir, out hit);
        hasLineOfSight = hit.collider != null && hit.collider.gameObject == target.gameObject && hit.distance < maxCheckDistance;
        if (hasLineOfSight)
        {
            angry = true;
        }

        anim.SetBool("angry", angry);

        stunTimer -= Time.deltaTime;

        if (angry && stunTimer < 0)
        {
            controller.Move(dir * speed * Time.deltaTime);
            transform.forward = dir;

            if (hit.collider.gameObject == target.gameObject && hit.distance < checkDistance)
            {
                target.hit(speedDecrease);
                stunTimer = stunTime;
            }
        }

        if (wasAngry == false && angry)
        {
            FEEL.PlaySound("angryEnemy" + Random.Range(1, 4).ToString());
        }
        wasAngry = angry;
    }
}
