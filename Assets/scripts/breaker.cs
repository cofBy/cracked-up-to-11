using UnityEngine;

public class breaker : MonoBehaviour
{
    [Header("detecting hit")]
    public float breakRadius;

    public float checkDistance;

    [Header("breaking")]
    public CharacterController speedSource;

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + speedSource.velocity * checkDistance, breakRadius);
        foreach(Collider hit in hits)
        {
            if(!hit.gameObject.CompareTag("breakable") || hit.gameObject == gameObject) continue;
            hit.gameObject.GetComponent<breakable>().hit(speedSource != null ? speedSource.velocity.magnitude : 1.0f, gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position + speedSource.velocity * checkDistance, breakRadius);
    }
}
